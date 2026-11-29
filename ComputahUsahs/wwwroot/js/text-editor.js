/**
 * @summary Sets up Quill text editors and keeps the hidden text fields updated.
 */
document.querySelectorAll('.text-editor').forEach(editor => {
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

    const content = editor.parentElement.querySelector('.text-content');

    if (content.value) {
        quill.clipboard.dangerouslyPasteHTML(content.value);
    }

    quill.on('text-change', function () {
        content.value = quill.getLength() === 1
            ? ''
            : quill.root.innerHTML;
    });
});

