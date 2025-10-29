Feature: OpenLibrary

A short summary of the feature
Background: 
	Given I have the base URL

@HappyPath
Scenario: Verify user details for mentioned API call
	When I use <methodType> method for the <apiCall>
	Then I should get <statusCode> response code
	And I verify <personalName> value is <personalValue>
	And I verify <alternateName> value is <alternateNameValue>
	Examples: 
	| methodType | apiCall                                   | statusCode | personalName  | personalValue | alternateName   | alternateNameValue         |
	| GET        | https://openlibrary.org/authors/OL1A.json |        200 | personal_name | Sachi Rautroy | alternate_names | Yugashrashta Sachi Routray |
