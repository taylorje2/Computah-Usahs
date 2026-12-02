/**
 * @summary Saves edited tickets via AJAX and updates the details page without reloading.
 */
import TicketRepository from './TicketRepository.js';

// The ticket details page supplies the API origin through this data attribute.
const container = document.querySelector("[data-api-base]");
const repo = new TicketRepository(container.dataset.apiBase);

// Form and error region used to submit and report ticket edits.
const editForm = document.querySelector("#editForm");
const editError = document.querySelector("#editError");

/**
 * Formats an HTML date input string (YYYY-MM-DD) as MM/DD/YYYY.
 * @param {string|null} dateString - The date string from the form, or null.
 * @returns {string} Formatted date or "None".
 */
function formatDueDate(dateString) {
    if (!dateString) return "None";
    const [year, month, day] = dateString.split("-");
    return `${month}/${day}/${year}`;
}

/**
 * Converts form values to API types, updates the ticket, and refreshes the page DOM on success.
 * @param {SubmitEvent} e - Browser form submission event.
 * @returns {Promise<void>}
 */
editForm.addEventListener("submit", async (e) => {
    e.preventDefault();

    try {
        editError.textContent = "";

        const formData = new FormData(editForm);
        const ticketData = Object.fromEntries(formData);
        // Antiforgery fields belong to the page, not the ticket API payload.
        delete ticketData.__RequestVerificationToken;

        // API enum and numeric fields require typed values rather than strings.
        ticketData.Id = Number(ticketData.Id);
        ticketData.ProjectId = Number(ticketData.ProjectId);
        ticketData.Priority = Number(ticketData.Priority);
        ticketData.Status = Number(ticketData.Status);

        if (ticketData.AssignedUserId === "") {
            ticketData.AssignedUserId = null;
        }

        if (ticketData.DueDate === "") {
            ticketData.DueDate = null;
        }

        await repo.update(ticketData.Id, ticketData);

        // Update the page fields in-place without reloading.
        const assignedSelect = editForm.querySelector('[name="AssignedUserId"]');
        const prioritySelect = editForm.querySelector('[name="Priority"]');
        const statusSelect = editForm.querySelector('[name="Status"]');

        document.getElementById("ticketTitle").textContent = ticketData.Title;
        document.getElementById("ticketAssigned").textContent = assignedSelect.options[assignedSelect.selectedIndex].text.trim();
        document.getElementById("ticketPriority").textContent = prioritySelect.options[prioritySelect.selectedIndex].text.trim();
        document.getElementById("ticketStatus").textContent = statusSelect.options[statusSelect.selectedIndex].text.trim();
        document.getElementById("ticketDueDate").textContent = formatDueDate(ticketData.DueDate);
        document.getElementById("ticketDescription").innerHTML = ticketData.Description || "";

        // Close the Bootstrap modal.
        const modalEl = document.getElementById("editTicketModal");
        bootstrap.Modal.getInstance(modalEl)?.hide();

    } catch (err) {
        editError.textContent = err.message;
    }
});