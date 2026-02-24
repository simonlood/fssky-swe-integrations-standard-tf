## This file contains variable declarations for MAIN-level variables. 
## The variable VALUES can be set through "*.auto.tfvars"-files (evalueted only at APPLY-phase) or with command line
variable "ENVIRONMENT_TYPE" {
  default = "dev"
  description = "environtment type (dev/test/prod)"
}
variable "ENVIRONMENT" {
  default = {}
  description = "Environment variables loaded from auto.tfvars file"
}
locals {
  ENVIRONMENT_VARIABLES = "${merge(var.ENVIRONMENT["defaults"], var.ENVIRONMENT[var.ENVIRONMENT_TYPE])}"
}