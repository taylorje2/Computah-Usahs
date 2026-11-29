/**
 * @summary Repo for ticket API calls from the browser.
 */
export default class TicketRepository {
    #baseAddress;
    constructor(baseAddress) {
        this.#baseAddress = baseAddress;
    }

    async #send(path = "", options = {}) {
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

    readAll(projectId) {
        return this.#send(`/project/${encodeURIComponent(projectId)}`);
    }

    read(id) {
        return this.#send(`/${encodeURIComponent(id)}`);
    }

    create(ticket) {
        return this.#send("", { method: "POST", body: JSON.stringify(ticket), headers: { "Content-Type": "application/json" } });
    }

    update(id, ticket) {
        return this.#send(`/${encodeURIComponent(id)}`, { method: "PUT", body: JSON.stringify(ticket), headers: { "Content-Type": "application/json" } });
    }

    delete(id) {
        return this.#send(`/${encodeURIComponent(id)}`, { method: "DELETE" });
    }
}