/**
 * @summary Sets up Quill text editors and keeps the hidden text fields updated.
 */
// Each rich-text editor keeps its HTML in a sibling hidden input for form submission.
document.querySelectorAll('.text-editor').forEach(editor => {
    // Create a Quill instance with a compact toolbar appropriate for project and ticket text.
    const quill = new Quill(editor, {
        theme: 'snow',
        placeholder: 'Enter text...',
        modules: {
            toolbar: [
                [{ header: [1, 2, 3, false] }],
                ['bold', 'italic', 'underline', 'strike'],
                [{ list: 'ordered' }, { list: 'bullet' }, { list: 'check' }],
                ['blockquote', 'code-block'],
                ['link'],
                ['clean']
            ]
        }
    });

    // Hidden input receives the editor HTML and is included when the surrounding form submits.
    const content = editor.parentElement.querySelector('.text-content');

    // Restore saved HTML when editing an existing record.
    if (content.value) {
        quill.clipboard.dangerouslyPasteHTML(content.value);
    }

    // Synchronize plain-empty editors with the hidden field and store HTML as text changes.
    /**
     * Updates the hidden form field whenever the rich-text editor changes.
     * @param {unknown} _event - Quill text-change metadata (unused).
     * @returns {void}
     */
    quill.on('text-change', function () {
        content.value = quill.getLength() === 1
            ? ''
            : quill.root.innerHTML;
    });
});

