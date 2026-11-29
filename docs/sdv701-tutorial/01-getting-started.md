<!-- Source: https://nmit-github.github.io/SDV701/docs/tutorial/getting-started (saved 2026-11-25) -->

# Lab 1: Getting Started

## Background

The software development tutorial is based on the development and refactoring of a Windows Forms Art Gallery application that records artists and their works.

The desktop application is a single-user application that saves its data to the hard drive, similar to the project created in SDV601.

During the tutorial, we will introduce a database for data persistence and develop a **three-tier application** developing our code with **loosely coupled software layers** and a **RESTful API**.

![](images/architecture-3a85f09b5eaa40ae6c3a0b7e4fe603a9.png)

We will investigate the application, identify areas exhibiting **code smells** and **refactor** the application to incorporate the RESTful API.

During the tutorial will also develop a **console application** used for testing and debugging our software and an ASP.NET MVC web application.

MVC (Model-View-Controller) is a pattern in software design commonly used to implement user interfaces, data, and controlling logic. It emphasizes the separation of the software's business logic and presentation. This "separation of concerns" provides for a better division of labour and improved maintenance. [1](#user-content-fn-1)

## Getting Started

Start by cloning the starter code from the [GitHub Classroom](https://classroom.github.com/a/KoYVOkxB).

> **TIP:**
>
> Use the Git branching workflow cresting a dev branch, committing your changes and then open and merge a pull request to merge your completed features with the main branch. If you are not familiar with the Git workflow review the following tutorial [https://guides.github.com/activities/hello-world/](https://guides.github.com/activities/hello-world/) it covers the recommended workflow with branches

Once you have the repository cloned open the project and investigate how it works, there are a number of code smells.

> **INFO:**
>
> Make a list of code smells you can identify in the application and possible solutions for refactoring.

Keep your list for later as we will look at refactoring and improving the structure of the application at a later point after creating the RESTful API.

> **INFO:**
>
> Identify the business objects in the application that we will need to persist to the database.

### Class Diagram

![](images/art-gallery-class-diagram-0cb5d2384aa1ee61e293b2af64b2131d.png)

## References

## Footnotes
1.

MDN contributors (2022, Feb 18). *MVC*. [https://developer.mozilla.org/en-US/docs/Glossary/MVC](https://developer.mozilla.org/en-US/docs/Glossary/MVC) [↩](#user-content-fnref-1)
