# CSE325-Team2-Project
CSE325-Team2-Project

1. Wilson Cardichon  
2. Jessica Kitchen
3. Pam Christison

Trello Board Link: https://trello.com/b/ehR4KNCj

README · MD
Novel Gatherings

Novel Gatherings is a book club management app. Running a book club usually means juggling group chats, spreadsheets, and reminders across several platforms. Novel Gatherings keeps everything in one place: the club's book list, the monthly hosting schedule, and each member's profile.

Live site: https://your-app-name.onrender.com

Note: The site is hosted on Render's free tier, which goes to sleep after 15 minutes without visitors. If the site hasn't been used in a while, the first page can take up to a minute to load. After that, it's fast.

Getting Started
Create an account
Go to the live site. You'll see the login page.
Select Register as a new user.
Enter your first and last name, email, address, and a password. A phone number is optional.
Select Register. You'll be logged in and taken to the home page.

Every member who registers joins the book club automatically.

Log in and out
Log in with your email and password on the login page.
Select Logout in the navigation menu to log out.

All pages except Login and Register require you to be logged in.

Using Novel Gatherings
Home

The home page shows the club's next meeting: the date, the host, and the book being discussed. Select the book's title to see its details. If no meeting is scheduled yet, you'll see a link to the hosting schedule. If a meeting is scheduled, you will see a link to the meeting details page.

Books

The Books page shows the club's book list in two sections:

Available to select: books that haven't been chosen for a meeting yet
Already selected: books that have been chosen for a meeting

On the Books page you can:

Search by title. Results update as you type, and the search isn't case-sensitive.
Sort either list by selecting a column heading (Title, Author, Year Published, or Genre).
Page through long lists using the controls under each list.
Recommend a new book by selecting Recommend a new book for the list. Title and author are required; year published and genre are optional. Recommended books are added to the club's list right away.
View details, edit, or delete a book using the links in its row.

Books that have been selected for a meeting can't be deleted.

Hosting Schedule

The Hosting Schedule page shows a card for each month, starting with the current month and continuing for the next 12 months. The schedule moves forward automatically at the start of each month.

To host a meeting: select Sign Up to Host on any month that needs a host. Choose a date within that month and a book from the available list, then select Sign Up. The book moves to the "Already selected" list.
To see a meeting's details: select a month that already has a host to see the date, host, location, and book.
To change your meeting: on your meeting's details page, select Edit Meeting to choose a different book or a different date within the same month.
To cancel your meeting: on your meeting's details page, select Delete Meeting. The month becomes available for someone else, and your book returns to the available list.

Each month can have one host. Only the host can edit or cancel a meeting, and past meetings can't be changed. This means if you go to a meetings detail page for a meeting you are not signed up to host, the edit and delete buttons will not be there.

Profile

Select Profile in the navigation menu to see:

Your personal information, which you can update with Edit Profile
Your upcoming hosting sign-ups
The books you've recommended

From your profile, you can also change your password or delete your account. Deleting your account is permanent. Your upcoming hosting sign-ups are cancelled and their books become available again. Books you recommended stay on the club's list.

For Developers
Tech stack
.NET 10 with Blazor Web App (interactive server rendering)
ASP.NET Core Identity for registration, login, and authorization
Entity Framework Core with PostgreSQL, hosted on Neon (Npgsql provider)
QuickGrid for the sortable, searchable, paginated book lists
Bootstrap, plus custom CSS variables for the club's colors and fonts
Docker and Render for deployment
Run the app locally

Prerequisites: the .NET 10 SDK and the EF Core tools (dotnet tool install --global dotnet-ef).

Clone the repository:
git clone [repository URL]
cd CSE325-Team2-Project
Restore packages:
dotnet restore
Store the database connection string in .NET User Secrets, so it never appears in the code or the repository. Ask a team member for the connection string.
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "[connection string]"
Run the app:
dotnet watch

Open the http://localhost:... address shown in the terminal.

The database schema is managed with EF Core migrations. If you change a model, create a migration with dotnet ef migrations add [Name], check the generated file, and tell the team before running dotnet ef database update, since everyone shares the same database.

Deployment:
The app is deployed to Render as a Docker web service, using the Dockerfile in the repository root. Render needs these environment variables:

Key	Value:
ConnectionStrings__DefaultConnection	The Neon connection string
PORT	8080

ASP.NET Core's data protection keys are stored in the database (the DataProtectionKeys table), so logins survive redeploys and the free tier's sleep periods.

Testing:
- Manually tested registration, login, logout, and access to protected pages while logged out
- Tested book create, read, update, delete, search, sort, and pagination
- Tested hosting sign-up, edit, and delete, including the one-host-per-month rule and host-only editing
- Tested account deletion with and without hosting sign-ups and recommended books
- Tested layouts at desktop and phone widths
Page: Lighthouse Performance	Accessibility	Best Practices	SEO	axe issues
- Home					
- Books					
- Hosting 				
- Members
- Profile

- W3C CSS Validator: 1 error, a false positive. allow-discrete in the .NET template's ReconnectModal.razor.css is valid CSS (CSS Transitions Level 2, supported by current browsers) that the validator doesn't recognize yet. We kept Microsoft's template code unchanged.

Testing login: gradertest@gmail.com
password: Gradertest123!

Team
Wilson Cardichon
Jessica Kitchen
Pam Christison

Credits
Bookshelf photo on the home page by Pam Christison
Built for CSE 325 (.NET Software Development) at BYU-Idaho
