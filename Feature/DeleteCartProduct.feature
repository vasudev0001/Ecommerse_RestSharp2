Feature: DeleteCartProduct

A short summary of the feature

@tag1
Scenario: Delete add to cart product
	Given Login to the application
	When create a request for product Add to cart button
	And Add product details to add a Add to cart "<testData>" 
	Then Validate the Add to cart response status code <statusCode> and message "<message>"
	When create a request for the delete cart product
	And send request to the delete cart product
	Then Validate delete cart product response status code <deleteCartProductStatusCode> and message "<deleteCartmessage>"

Examples: 
| statusCode | message               | deleteCartProductStatusCode | deleteCartmessage         | testData |
| 200        | Product Added To Cart | 200                         | Product Removed from cart | set1     |
