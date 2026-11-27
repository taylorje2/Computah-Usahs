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