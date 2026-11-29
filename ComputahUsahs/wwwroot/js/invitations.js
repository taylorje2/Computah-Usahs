/**
 * @summary Copies invitation codes and creates new invitation codes.
 */
const invitationCode = document.getElementById('invitationCode');
const copyButton = document.getElementById('copyCode');

// code gets generated and the user can copy it to clipboard using the copy button in the modal
if (copyButton && invitationCode) {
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