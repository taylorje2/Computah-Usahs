# Project Goose 🪿

## 📋Overview
Our idea for the project was a project management app. The app features project organization in the form of internal dashboards that include tabs for project overviews, kanban boards, project resource links, and contributor management. Additionally, users will be able to create their own accounts to save projects, invite other contributors, and manage general security.

### ✨ Features:
- An `account registration and login system` that allows users to securely access their projects and participate in projects they have joined.
- A `dashboard` where users can see tables for projects they own and projects they have joined.
- An editable `project overview` where project owners can put a description of the project and other relevant information using a rich text text editor.
- A project `kanban board` where users can create, edit, or delete tickets for a project. Users can assign tickets to themselves or others and assign due dates, priority levels, and statuses (backlog, active, resolved, or closed).
- A `resources page` where project owners and contributors may post resources relevant to the project they are in, such as links to external sources and downloadable files. 
- A project `contributors page` where project members can see a tables of fellow contributors. Project owners can invite new contributors via an invite code. Users may use the invite code they are provided by a project owner to join a project. 

### 👥 Contributors:
- Jayden Taylor
- Steven Mullins

## ♿ Accessibility
### POUR WCAG guidelines:
#### Perceivable:
- Used contrasting colors for text, backgrounds, buttons, and other UI components for readability.
- Used descriptive headings.
- Implemented responsive layouts using Bootstrap for different screen sizes. 
#### Operable:
- Keyboard navigation is supported throughout the site. 
- Buttons and links were used to allow users to navigate and interact with the application.

#### Understandable:
- Styling and navigation remained cosistent across pages.
- Descriptive form labels, button text, and validation messages were used.
- Project functionality was organized into clearly labeled navigation tabs.

#### Robust:
- Used semantic HTML elements to provide hierarchal page structures.

#### Other Notes:
- Accessibility tests were performed on each page through Google's Lighthouse tool and received scores of 100%. 

## 🤖 AI Disclosure
### Design
- ChatGPT was used for explaining and providing examples for styling components that were added to the app's design. The examples provided by AI taught us how to use Bootstrap classes as well as hand-made css classes to our advantages to achieve desired styling.
- ChatGPT was also used for explaining bugs we ran into while styling the app, such as bootstrap classes clashing with styling classes that were hand-written, and how to set persistent styling across all pages from the `_Layout.cshtml`.

### Code
- ChatGPT and Claude were used for explaining and providing examples for unfamiliar or forgotten concepts related to REST APIs, AJAX, authentication, authorization, antiforgery tokens, using the Quill rich text editor, and HTML sanitization. It was also used to help debug any issues we ran into without directly providing the code solution. AI's assistance with these topics gave us additional knowledge on how to implement them into this project and future projects.

### Testing & Other Components
- ChatGPT was also used for breaking down project requirements, dividing responsibilities, making requirement and accessibility checklists, and organizing tasks for our personal kanban. This is a practice commonly used in software development, including in the company at which Steven and I work. AI's assistance with organization gave us a new perspective on how we can better organize and prepare to complete future projects inside and outside of class.
- ChatGPT and Copilot were used to examine comments and documentation to ensure accuracy and recommend missing components. AI's assistance with the documentation helped us better understand how to go about writing comments to ensure that they provide enough context for our code. 