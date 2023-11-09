# Auction website specification

## Technical Requirements

### Technologies used
1. Explain what programming language, framework, architecture, database you have chosen to use and why?
- For this task i used C#, html, CSS for my programming languages.
- The framework i used is .NET core.
- The architecture i used is MVVM(Model-View-ViewModel).
- The database i used is Microsoft Sql server. 
- I chose to use all of these because i have the most knowledge in all of these things.
### Storing login credentials 
2. Explain how authentication and authorization is going to work and why? Are you going to store login credentials yourself or use an identity server? if you are storing login credentials, how are they stored?
- Authentication i am making myself by making my own log in page and authenticating the person with cookies and the password i will store with hashing salt and pepper. Without loging in you will not see the pages New auction.
3. Describe your database schema.
- The main table is the auction table. An auction hes exactly one user, one or more bids and one or more images.  User credentials are stored in the user table as a password hash and a salt. 
![AuctionWebsiteDatabase.jpg](AuctionWebsiteDatabase.jpg)
4. Are you going to use an ORM (entity framework)?
- Yes im using ORM which is Entity franework core.


## Aplication overview

This aplication should list all of the auctions on the frontpage. If there are no auctions you can click the New auction button where you will be redirected to another page and will be able to add all the info about the auction and then submit it and it will appear in the frontpage. But to get on the New auction page you have to register an account and login. As well as you can click on the auction and it will show u all of its information and you can bid on it. You can also sort by category and go into a dropdown on the top to filter your own auctions, auctions you have won or all auctions.

## New auction

#### Functionality

This page should contain a form for submitting a new auction to our auction application.
The page should save the submitted auction to the database when the user clicks the "submit" button.
When image is first uploaded its not connected to a specific auction because the auction you're creating does not exist yet. We keep track of uploaded images using hidden form fields. We only support png images.

#### URL

The page should have the following URL:

`http://localhost:<PORT>/new`

#### Mockup

The page should look like this:

![NewAuction.jpg](NewAuction.jpg)

#### From

* The form should display error messages for failed field validations

The form should have the following fields:

1. Tittle
   - Should accept text (single line)
   - Should be required
   - Should validate that the input is between 1 and 100 characters long
2. Category
   - Should be written as markdown list
   - Should be required
   - Should be one of cars, Furniture and interior, 
    equipment for cars, boats and motorbikes, clothing, cosmetics and accessories, newly used mobile phones
3. Description
   - Should accept textarea (Multi line)
   - Should be optional
4. End time and date
   - Should be a DateTime
   - Should be required
   - Should validate that the DateTime is in the future and minimum 1 hour into the future
5. Reserve price
   - Should accept an integer number
   - Should be required
   - Should use currency NOK (Norwegian krone)
   - Should validate that the number is atleast 1
6. Upload image
   - Should accept a uploaded file (HINT: `<input type="file">`)
   - Should be optional
   - Should validate that the filename has a `.png`, `.jpg` or `.jpeg` file extension
7. Submit
   - Should be a button
   - Should submit the form

## Auction List

#### Functionality

This page should list all the auctions along with their time limit and all the information of the auction itself. The page should read submitted auctions from the database.

If there is no bid put in then the Highest bid: should say N/A.

The page should have an "New Auctions" button which navigates to the "New Auctions Page".

The category filter should filter the auctions by what filter the person has selected so if the person has selected cars it should only show cars

The page should also have an auction dropdown in the navbar which then shows My auctions, completed auctions and all auctions. My auctions should show all of your auctions you have created. completed auctions should show all of the actions that you were apart of that are completed and all auctions should just go back to the front page


#### URL

The page should have the following URL:

`http://localhost:<PORT>/`

#### Mockup

The page should look like this:

![AuctionList.jpg](AuctionList.jpg)

## Auction Page

#### Functionality

This page should let users view a auction and submit a bid for the auction. The page should read submitted information about the auction from the database. Which auction to show is determined by the `auction-id` in the URL.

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


## Login Page

#### Functionality

This page should let users write in their username and password that they made in the register page to login.If they do not have an account they can click on the reigister button and will be redirected to the register page.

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

## Register Page

#### Functionality

This page should let users write their username password name email and phone number. Then when they click the register button they will be allowed to go to the login page and login. When they click the register button all the information will be saved to the database and the password will be saved using hashing with salt and pepper.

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


## Completed auction Page

#### Functionality

This page should let users see that the auction is completed and who won the auction. The contact details for winner or seller should only be shown if you are the winnder or seller
#### URL

The page should have the following URL:

`http://localhost:<PORT>/auction/{auction-id}`

#### Mockup

The page should look like this:

![AuctionCompleted.jpg](AuctionCompleted.jpg)


### Won auctions page / My auctions page 

#### Functionality

Won auctions page should show a list of all the auctions the current user has won. The my auctions page should show all of the auctions the current user has created.
#### URL

The page should have the following URL:

`http://localhost:<PORT>/wonauctions`
`http://localhost:<PORT>/myauctions`

#### Mockup

The pages should look like this:

![WonAuction.jpg](WonAuction.jpg)
