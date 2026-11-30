/**
 * @summary Saves edited tickets and reloads the page when it succeeds.
 */
import TicketRepository from './TicketRepository.js';

// The ticket details page supplies the API origin through this data attribute.
const container = document.querySelector("[data-api-base]");
const repo = new TicketRepository(container.dataset.apiBase);

// Form and error region used to submit and report ticket edits.
const editForm = document.querySelector("#editForm");
const editError = document.querySelector("#editError");

/**
 * Converts form values to API types, updates the ticket, and reloads on success.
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

        window.location.reload();

    } catch (err) {
        editError.textContent = err.message;
    }
});