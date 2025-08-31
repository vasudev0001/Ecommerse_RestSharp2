Feature: AddToCart

A short summary of the feature

@tag1 
Scenario Outline: Add a product to the cart
	Given Login to the application
	When create a request for product Add to cart button
	And get the payload from the json data "<testData>"
	And Add product details to add a Add to cart  
	Then Validate the Add to cart response status code <statusCode> and message "<message>"

Examples: 
| statusCode | message               | testData   |
| 200        | Product Added To Cart | set1       |
| 200        | Product Added To Cart | set2       |
| 200        | Product Added To Cart | set3       |
