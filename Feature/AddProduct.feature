Feature: Add a producct to the Ecommerce application

A short summary of the feature

@tag1
Scenario Outline: Add Product with valid data
	Given Login to the application
	And create a request to add a product
	And add product details with form data
	When send reques to add a product
	Then Check the response message "<message>" and status code <responseCode>

	Examples: 
	| message                    | responseCode |
	| Product Added Successfully | 201          |