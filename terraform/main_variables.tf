## This file contains variable declarations for MAIN-level variables. 
## The variable VALUES can be set through "*.auto.tfvars"-files (evalueted only at APPLY-phase) or with command line
variable "ENVIRONMENT_IDENTIFIER" {
  default     = "fs"
  description = "customer, system or data hub identifier. This value makes created resource names unique (f.ex storage account) and is REQUIRED to be changed per deployment"
}
variable "ENVIRONMENT_TYPE" {
  default     = "dev"
  description = "environtment type (dev/test/prod)"
}
variable "ENVIRONMENT" {
  default     = {}
  description = "Environment variables loaded from auto.tfvars file"
}
locals {
  ENVIRONMENT_VARIABLES = merge(var.ENVIRONMENT["defaults"], var.ENVIRONMENT[var.ENVIRONMENT_TYPE])
}
