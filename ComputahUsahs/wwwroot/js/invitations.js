/**
 * @summary Copies invitation codes and creates new invitation codes.
 */

// DOM element containing the generated invitation code.
const invitationCode = document.getElementById('invitationCode');
// DOM button used to copy the generated code.
const copyButton = document.getElementById('copyCode');

// Enable clipboard copying only when both required modal elements exist.
if (copyButton && invitationCode) {
    /**
     * Copies the invitation code and reports success or a clipboard error.
     * @param {MouseEvent} _event - The browser click event (unused).
     * @returns {void}
     */
    copyButton.addEventListener('click', function () {
        navigator.clipboard.writeText(invitationCode.value)
            .then(() => {
                copyButton.textContent = 'Copied!';
            })
            .catch(error => {
                console.error('Failed to copy:', error);
            });
    });
}

const inviteForm = document.getElementById('inviteForm');
const invitationResult = document.getElementById('invitationResult');
const inviteError = document.getElementById('inviteError');

if (inviteForm) {
    /**
     * Requests a project invitation code and displays it or the returned error.
     * @param {SubmitEvent} e - Browser form submission event.
     * @returns {Promise<void>}
     */
    inviteForm.addEventListener('submit', async (e) => {
        e.preventDefault();

        try {
            inviteError.textContent = '';

            const projectId = document.getElementById('inviteProjectId').value;
            const baseAddress = inviteForm.dataset.apiBase;
            const token = inviteForm.querySelector(
                'input[name="__RequestVerificationToken"]'
            ).value;

            const response = await fetch(`${baseAddress}/${projectId}`, {
                method: 'POST',
                credentials: 'include',
                headers: {
                    'RequestVerificationToken': token
                }
            });

            if (!response.ok) {
                throw new Error(`HTTP ${response.status}`);
            }

            const data = await response.json();

            invitationCode.value = data.code;
            invitationResult.classList.remove('d-none');
            copyButton.textContent = 'Copy';
        }
        catch (error) {
            inviteError.textContent = error.message;
        }
    });
}