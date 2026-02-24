ENVIRONMENT = {
  defaults = {
    NAME_PREFIX = "fs-int-swecommon"
    REGION      = "swedencentral"
  }
  dev  = {
    "IFS_URI" = "https://ifs-test.l-t.se/int/ifsapplications/projection/v1/"
    storage_policy_internal_blob_delete_older_than_d = 30
  }
  test = {
    "IFS_URI" = "https://ifs-test.l-t.se/int/ifsapplications/projection/v1/"
    storage_policy_internal_blob_delete_older_than_d = 30
  }
  prod = {
    "IFS_URI" = "https://ifs-prod.l-t.se/int/ifsapplications/projection/v1/"
    storage_policy_internal_blob_delete_older_than_d = 90
  }
}
