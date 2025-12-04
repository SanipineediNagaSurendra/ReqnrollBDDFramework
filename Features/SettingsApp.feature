Feature: SettingsApp

A short summary of the feature

@tag1
Scenario: Validating Systemplugin
	Given I Lauch the app
	When User select the 'System' plugin
	And User selects 'Gestures' plugin
	And User select 'Double press power button' plugin
	Then verify 'Use double press' button disable
