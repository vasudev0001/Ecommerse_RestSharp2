Feature: Order Product

A short summary of the feature

@tag1
Scenario Outline: Add a product and order it
	Given Login to the application
	And create a request to add a product
	And add product details with form data
	When send reques to add a product
	And create and send request for create order
	Then Validate the create order response status code <statusCode> and message "<message>" 
Examples: 

| statusCode | message                   |
| 201        | Order Placed Successfully |