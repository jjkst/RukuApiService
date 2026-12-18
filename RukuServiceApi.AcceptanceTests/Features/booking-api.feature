# Generated from UseCaseFlow_Booking.md. Change the use-case flow and regenerate; don't edit by hand.
@booking-api
Feature: Booking API

API checks from the use-case flow: each one calls the API the way the person would, and checks what it answers.

@UC1 @api
Scenario: UC1 API 1: The guest lists the bookings
	Given the owner has launched Website Audit and opened 10–20 Jan with 9 AM and 10 AM, and the customer has registered
	When the guest lists the bookings
	Then the response is 401

@UC1 @api
Scenario: UC1 API 2: The customer books Website Audit on 15 Jan at 9 AM
	Given the owner has launched Website Audit and opened 10–20 Jan with 9 AM and 10 AM, and the customer has registered
	When the customer books Website Audit on 15 Jan at 9 AM
	Then the response is 201

@UC2 @api
Scenario: UC2 API 1: The customer moves their booking to 10 AM
	Given the customer has a 9 AM booking on 15 Jan for Website Audit
	When the customer moves their booking to 10 AM
	Then the response is 200

@UC3 @api
Scenario: UC3 API 1: The customer cancels their booking
	Given the customer has a 9 AM booking on 15 Jan for Website Audit
	When the customer cancels their booking
	Then the response is 204

@UC3 @api
Scenario: UC3 API 2: The customer cancels their booking, then asks for the Website Audit slots on 15 Jan
	Given the customer has a 9 AM booking on 15 Jan for Website Audit
	When the customer cancels their booking, then asks for the Website Audit slots on 15 Jan
	Then 9 AM is offered again

@UC4 @api
Scenario: UC4 API 1: Alice books Website Audit on 15 Jan at 9 AM, then Bob asks for the Website Audit slots on 15 Jan
	Given Alice and Bob have registered, and the owner has opened 15 Jan for Website Audit with 9 AM and 10 AM
	When Alice books Website Audit on 15 Jan at 9 AM, then Bob asks for the Website Audit slots on 15 Jan
	Then only 10 AM is offered

@UC4 @api
Scenario: UC4 API 2: Alice books Website Audit on 15 Jan at 9 AM, then Bob books Website Audit on 15 Jan at 9 AM
	Given Alice and Bob have registered, and the owner has opened 15 Jan for Website Audit with 9 AM and 10 AM
	When Alice books Website Audit on 15 Jan at 9 AM, then Bob books Website Audit on 15 Jan at 9 AM
	Then the response is 409 SLOT_TAKEN

@UC4 @api
Scenario: UC4 API 3: Alice books Website Audit on 15 Jan at 9 AM, then Bob lists the bookings
	Given Alice and Bob have registered, and the owner has opened 15 Jan for Website Audit with 9 AM and 10 AM
	When Alice books Website Audit on 15 Jan at 9 AM, then Bob lists the bookings
	Then Alice's booking is not listed

@UC5 @api
Scenario: UC5 API 1: The owner adds a Website Audit window from 18 to 25 Jan at 9 AM
	Given the owner has a Website Audit window from 10 to 20 Jan
	When the owner adds a Website Audit window from 18 to 25 Jan at 9 AM
	Then the response is 409 DUPLICATE_AVAILABILITY

@UC5 @api
Scenario: UC5 API 2: The customer adds a Website Audit window from 21 to 22 Jan at 9 AM
	Given the owner has a Website Audit window from 10 to 20 Jan
	When the customer adds a Website Audit window from 21 to 22 Jan at 9 AM
	Then the response is 403
