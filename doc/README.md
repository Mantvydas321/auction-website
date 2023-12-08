# Auction website specification

## Technical Requirements

### Technologies Used

**Programming Languages**: C#, HTML, CSS 

**Frameworks**: .NET Core, ASP.NET Core, Razor Pages, Entity Framework Core

**Architectures**: MVVM(Model-View-ViewModel)

**Database**: Microsoft SQL Server, Entity Framework Core

**Justification**: I chosen to use these technologies because i have the most knowledge in these technologies 
and I think they are the best for this project.

### Authentication and Authorization

I am implementing authentication and authorization myself.

I am using cookies to authenticate the user and I am using hashing with salt and pepper to store the password in the database.

I am using authorization to make sure that only the user that created the auction can edit it and only the user that won the auction
can see the contact details of the seller and the seller can only see the contact details of the winner.


### Database Schema

![AuctionWebsiteDatabase.jpg](AuctionWebsiteDatabase.jpg)

The main table of the database is the auction table.
An auction has exactly one user, one or more bids, and one or more images. 
User credentials are stored in the user table as a password hash and a salt. 

I am using entity framework core as an ORM to access the database.


## Functional requirements

### Overview

But to get on the New auction page you have to register an account and login.

The front page should list all auctions on the site. Auctions can be filtered based on category, type: all auctions, my auctions, won auctions.

The user can click the "New auction" to be redirected to the "Create auction" page where they 
register information about the item they want to sell and can create a new auction.

The user can also clik on an existing to show information about the item. The user can also bid on the auction of its not done.

### New Auction Page 

#### Functionality

This page should contain a form for submitting a new auction to our auction application.

The page should save the submitted auction to the database when the user clicks the "submit" button.

When image is first uploaded its not connected to a specific auction because the auction you're creating does not exist yet.
We keep track of uploaded images using hidden form fields. We only support png images.

#### URL

The page should have the following URL:

`http://localhost:<PORT>/new`

#### Mockup

The page should look like this:

![NewAuction.jpg](NewAuction.jpg)

#### From

* The form should display error messages for failed field validations

The form should have the following fields:

1. Title
   - Should accept text (single line)
   - Should be required
   - Should validate that the input is between 1 and 100 characters long
2. Category
   - Should be written as markdown list
   - Should be required
   - Should be one of 
     - cars
     - Furniture and interior
     - Equipment for cars
     - Boats and Motorbikes
     - Clothing
     - Cosmetics and accessories
     - Newly used mobile phones
3. Description
   - Should accept textarea (Multi line)
   - Should be optional
4. End time and date
   - Should be DateTime
   - Should be required
   - Should validate that the time is minimum 1 hour into the future
5. Reserve price
   - Should accept an integer number
   - Should be required
   - Should use currency NOK (Norwegian krone)
   - Should validate that the number is at least 1
6. Upload image
   - Should accept a uploaded file (HINT: `<input type="file">`)
   - Should be optional
   - Should validate that the filename has a `.png`, `.jpg` or `.jpeg` file extension
7. Submit
   - Should be a button
   - Should submit the form

### Auction List Page

#### Functionality

This page should list all the auctions along with their time limit and all the information of the auction itself.
The page should read submitted auctions from the database.

If there is no bid put in then the Highest bid: should display N/A.

The page should have an "New Auctions" button which navigates to the "New Auctions Page".

The category filter should filter the auctions by what filter the person has selected so if the person has selected cars it should only show cars

The page should also have an auction dropdown in the navbar which then shows My auctions, completed auctions and all auctions. My auctions should show all of your auctions you have created. completed auctions should show all of the actions that you were apart of that are completed and all auctions should just go back to the front page


#### URL

The page should have the following URL:

`http://localhost:<PORT>/`

#### Mockup

The page should look like this:

![AuctionList.jpg](AuctionList.jpg)

### Auction Page

#### Functionality

This page should let users view a auction and submit a bid for the auction.
The page should read submitted information about the auction from the database.
Which auction to show is determined by the `auction-id` in the URL.

#### URL

The page should have the following URL:

`http://localhost:<PORT>/auction/{auction-id}`

#### Mockup

The page should look like this:

![AuctionWebpage.jpg](AuctionWebpage.jpg)

#### Form

* The form should display error messages for failed field validations

The form should have the following fields:

1. Bid
   - Should accept numbers
   - Should be required
   - Should use the currency NOK (Norwegian Krone)
   - Should validate that the input is not negative 
2. Submit
   - Should be a button
   - Should submit the form

### Login Page

#### Functionality

This page should let users write in their username and password that they made in the register page to login.
If they do not have an account they can click on the register button and will be redirected to the register page.

#### URL

The page should have the following URL:

`http://localhost:<PORT>/login`

#### Mockup

The page should look like this:

![LoginPage.jpg](LoginPage.jpg)

#### Form

* The form should display error messages for failed field validations

The form should have the following fields:

1. Username
   - Should accept text (single line)
   - Should be required
   - Should validate that the input is a valid username saved in the database
2. Password
   - Should accept text (single line)
   - Should be required
   - Should validate that the input is a valid password saved in the database
3. Login
   - Should be a button
   - Should log you in on the website
2. Register
   - Should be a button
   - Should redirect you to the register page

### Register Page

#### Functionality

This page should let users write their username password name email and phone number.

Then when they click the register button they will be allowed to go to the login page and login.

When they click the register button all the information will be saved to the database and the password
will be saved using hashing with salt and pepper.

#### URL

The page should have the following URL:

`http://localhost:<PORT>/register`

#### Mockup

The page should look like this:

![RegisterPage.jpg](RegisterPage.jpg)

#### Form

* The form should display error messages for failed field validations

The form should have the following fields:

1. Username
   - Should accept text (single line)
   - Should be required
   - Should validate that the input is8-16 characters
2. Password
   - Should accept text (single line)
   - Should be required
   - Should validate that the input is 8-16 characters
3. Name
   - Should accept text (single line)
   - Should be required
   - Should validate that the input is between 1 and 50 characters long
4. Email
   - Should accept text (single line)
   - Should be required
   - Should validate that the input is a valid Email adress
5. Phone number
   - Should accept text (single line)
   - Should be required
   - Should validate that the input is between 8 and 9 characters long
6. Register
   - Should be a button
   - Should submit and save everything in the database


### Completed Auction Page

#### Functionality

This page should let users see that the auction is completed and who won the auction.
The contact details for winner or seller should only be shown if you are the winner or seller

#### URL

The page should have the following URL:

`http://localhost:<PORT>/auction/{auction-id}`

#### Mockup

The page should look like this:

![AuctionCompleted.jpg](AuctionCompleted.jpg)


### Won Auctions page / My Auctions page 

#### Functionality

Won auctions page should show a list of all the auctions the current user has won.
The my auctions page should show all of the auctions the current user has created.

#### URL

The page should have the following URL:

`http://localhost:<PORT>/wonauctions`
`http://localhost:<PORT>/myauctions`

#### Mockup

The pages should look like this:

![WonAuction.jpg](WonAuction.jpg)
