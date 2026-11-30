/**
 * @summary Encapsulates ticket API calls and shared request authentication.
 */
export default class TicketRepository {
    // Base URL of the ticket API.
    #baseAddress;

    /**
     * Creates a repository for ticket endpoints.
     * @param {string} baseAddress - The API base URL, such as an origin or route prefix.
     */
    constructor(baseAddress) {
        this.#baseAddress = baseAddress;
    }

    /**
     * Sends an authenticated fetch request and converts HTTP failures into JavaScript errors.
     * @param {string} path - Path appended to the configured API base address.
     * @param {RequestInit} options - Fetch options such as method, body, and headers.
     * @returns {Promise<object|null>} Parsed JSON response, or null for 204 responses.
     * @throws {Error} When the API response is not successful.
     */
    async #send(path = "", options = {}) {
        // Include the MVC antiforgery token required by mutating API endpoints.
        const token = document.querySelector(
            'input[name="__RequestVerificationToken"]'
        ).value;

        const response = await fetch(`${this.#baseAddress}${path}`, {
            ...options,
            credentials: "include",
            headers: {
                ...options.headers,
                "RequestVerificationToken": token
            }
        });

        if (!response.ok) {
            const detail = await response.text();
            throw new Error(`HTTP ${response.status} ${response.statusText}: ${detail}`);
        }

        if (response.status === 204) return null;

        return response.json();
    }

    /**
     * Reads all tickets for a project.
     * @param {number|string} projectId - Identifier of the project.
     * @returns {Promise<object[]>} The project's tickets.
     */
    readAll(projectId) {
        return this.#send(`/project/${encodeURIComponent(projectId)}`);
    }

    /**
     * Reads one ticket.
     * @param {number|string} id - Identifier of the ticket.
     * @returns {Promise<object>} The ticket record.
     */
    read(id) {
        return this.#send(`/${encodeURIComponent(id)}`);
    }

    /**
     * Creates a ticket.
     * @param {object} ticket - Ticket fields to send in the request body.
     * @returns {Promise<object>} The newly created ticket.
     */
    create(ticket) {
        return this.#send("", { method: "POST", body: JSON.stringify(ticket), headers: { "Content-Type": "application/json" } });
    }

    /**
     * Updates a ticket.
     * @param {number|string} id - Identifier of the ticket to update.
     * @param {object} ticket - Replacement ticket fields.
     * @returns {Promise<null>} A null result for the API's 204 response.
     */
    update(id, ticket) {
        return this.#send(`/${encodeURIComponent(id)}`, { method: "PUT", body: JSON.stringify(ticket), headers: { "Content-Type": "application/json" } });
    }

    /**
     * Deletes a ticket.
     * @param {number|string} id - Identifier of the ticket to delete.
     * @returns {Promise<null>} A null result for the API's 204 response.
     */
    delete(id) {
        return this.#send(`/${encodeURIComponent(id)}`, { method: "DELETE" });
    }
}