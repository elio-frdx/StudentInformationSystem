<%@ Page Title="About" Language="vb" MasterPageFile="~/Site.Master" AutoEventWireup="false" CodeBehind="About.aspx.vb" Inherits="StudentInformationSystem.About" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container mt-4">
        <h2>About This Student Information System</h2>

        <p>
            This web application was developed as a capstone project for the course
            <strong>“Programming with Generative AI”</strong> at the       
            <strong>University of St. Gallen (Unisg)</strong>.
            It simulates a basic Student Information System (SIS) and is intended
            solely for academic demonstration purposes.
        </p>
        
        <p>
            The system includes full-stack features such as:
        </p>

        <ul>
            <li>Admin and student roles with login/logout authentication</li>
            <li>Automatic user creation with secure password hashing</li>
            <li>Course listing, filtering, and enrollment with confirmation</li>
            <li>Email notifications on successful enrollment</li>
            <li>Admin dashboard for managing students, courses, and enrollments</li>
            <li>PostgreSQL backend hosted via Supabase</li>
            <li>All development assisted by generative AI tools</li>
        </ul>

        <p>
            The application is built using <strong>ASP.NET Web Forms (VB.NET)</strong> and
            styled with <strong>Bootstrap 4</strong>. All student and course data are
            <strong>fictional and stored temporarily for testing</strong>.
        </p>

        <h4 class="mt-4">🔐 Test Accounts</h4>
        <ul>
            <li><strong>Admin:</strong> <code>admin@example.com</code></li>
            <li><strong>Student:</strong> <code>student@example.com</code></li>
            <li><strong>Password for both:</strong> <code>password123</code></li>
        </ul>

        <h4 class="mt-4">🧪 How to Test the project    
        <p></p> <!-- Adds vertical space -->
            <ol>
                <li>Start by exploring the site as a visitor (e.g., view the Courses page).</li>
                <li>Log in as the <strong>admin</strong> account and go to the <strong>Manage Students</strong> page.</li>
                <li>Create a new student using <strong>your own email address</strong>. A random password will be displayed immediately after creation.</li>
                <li>While still logged in as admin, visit the <strong>Dashboard</strong> to view current student and enrollment statistics.</li>
                <li>Log out, and log in using the newly created student account credentials.</li>
                <li>Browse and filter available courses on the <strong>Enroll</strong> page.</li>
                <li>Enroll in a course, this will send a confirmation email to the address you used. You can view your active courses in your student profile.</li>
            </ol>       
        <p>
            To begin, <a href="Login.aspx" class="btn btn-outline-primary btn-sm">click here to log in</a>.
        </p>
    </div>
</asp:Content>
