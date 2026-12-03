using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using net_pc_interview_backend.Data;
using net_pc_interview_backend.Entities;

namespace net_pc_interview_backend.Controllers
{
    /// REST API controller for managing contacts.
    /// Read operations are public; write operations require authentication.
    [ApiController]
    [Route("api/[controller]")]
    public class ContactsController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly ILogger<ContactsController> _logger;

        // Injects the database context and logger via dependency injection.
        public ContactsController(AppDbContext context, ILogger<ContactsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET /api/contacts
        // Returns a list of all contacts. Accessible without authentication.
        // 200 OK with list of contacts, or 500 on database error.
        [HttpGet]
        public async Task<IActionResult> GetAllContacts()
        {
            try
            {
                var contacts = await _context.Contacts.ToListAsync();
                return Ok(contacts);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to read contacts");
                return StatusCode(500, new { Message = "Could not load contacts." });
            }
        }
        
        // POST /api/contacts
        // Creates a new contact. Requires authentication.
        // Returns 400 if the email already exists in the database.
        //<param name="contact">Contact data from request body.</param>
        //201 Created with the new contact, 400 on validation error, 500 on server error.
        [Authorize] 
        [HttpPost]
        public async Task<IActionResult> CreateContact([FromBody] Contact contact)
        {
            try
            {
                if (contact.Subcategory == null) contact.Subcategory = string.Empty;

                var emailExists = await _context.Contacts.AnyAsync(c => c.Email == contact.Email);
                if (emailExists)
                {
                    return BadRequest(new { Message = "Email already exists in the database." });
                }

                _context.Contacts.Add(contact);
                await _context.SaveChangesAsync();

                return StatusCode(201, contact);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create contact");
                return StatusCode(500, new { Message = "Could not save the contact." });
            }
        }

        // PUT /api/contacts/{id}
        // Updates an existing contact by ID. Requires authentication.
        // Returns 400 if the ID in the URL does not match the body, or if the email is taken.
        // <param name="id">Contact ID from the URL.
        // Updated contact data from request body.
        // 204 No Content on success, 400/404 on validation error, 500 on server error.
        [Authorize] 
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateContact(int id, [FromBody] Contact updatedContact)
        {
            try
            {
                if (id != updatedContact.Id)
                {
                    return BadRequest(new { Message = "ID mismatch." });
                }

                var existingContact = await _context.Contacts.FindAsync(id);
                if (existingContact == null)
                {
                    return NotFound(new { Message = "Contact not found." });
                }

                var emailConflict = await _context.Contacts.AnyAsync(c => c.Email == updatedContact.Email && c.Id != id);
                if (emailConflict)
                {
                    return BadRequest(new { Message = "Email is already taken by another contact." });
                }

                if (updatedContact.Subcategory == null) updatedContact.Subcategory = string.Empty;

                existingContact.FirstName = updatedContact.FirstName;
                existingContact.LastName = updatedContact.LastName;
                existingContact.Email = updatedContact.Email;
                existingContact.Phone = updatedContact.Phone;
                existingContact.BirthDate = updatedContact.BirthDate;
                existingContact.Category = updatedContact.Category;
                existingContact.Subcategory = updatedContact.Subcategory;

                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to update contact {ContactId}", id);
                return StatusCode(500, new { Message = "Could not update the contact." });
            }
        }

        // DELETE /api/contacts/{id}
        // Deletes a contact by ID. Requires authentication.
        // Contact ID from the URL.
        // 204 No Content on success, 404 if not found, 500 on server error.
        [Authorize] 
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteContact(int id)
        {
            try
            {
                var contact = await _context.Contacts.FindAsync(id);
                if (contact == null)
                {
                    return NotFound(new { Message = "Contact not found." });
                }

                _context.Contacts.Remove(contact);
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to delete contact {ContactId}", id);
                return StatusCode(500, new { Message = "Could not delete the contact." });
            }
        }
    }
}