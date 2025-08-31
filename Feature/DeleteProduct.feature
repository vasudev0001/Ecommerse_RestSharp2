Feature: DeleteProduct

A short summary of the feature

@tag1
Scenario Outline: Delete product from the application
	Given Login to the application
	And create a request to add a product
	And add product details with form data
	When send reques to add a product
	And create and send request for create order
	And create request for the delete product
	And send request to delete order
	Then Validate the delete response status code <statusCode> and message "<message>"

	Examples: 
	| statusCode | message                     |
	| 200        | Orders Deleted Successfully |


