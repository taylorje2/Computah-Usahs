/**
 * @summary Saves edited tickets and reloads the page when it succeeds.
 */
import TicketRepository from './TicketRepository.js';

const container = document.querySelector("[data-api-base]");
const repo = new TicketRepository(container.dataset.apiBase);

const editForm = document.querySelector("#editForm");
const editError = document.querySelector("#editError");

editForm.addEventListener("submit", async (e) => {
    e.preventDefault();

    try {
        editError.textContent = "";

        const formData = new FormData(editForm);
        const ticketData = Object.fromEntries(formData);
        delete ticketData.__RequestVerificationToken;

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