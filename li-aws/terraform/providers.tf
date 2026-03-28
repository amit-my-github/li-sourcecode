provider "aws" {
  region = var.env.region

  ignore_tags {
    key_prefixes = ["wk_", "wk-", "dr_"]
    keys         = ["latest_restorable_time", "root_block_device*", "wk-ec2-resources-backup-li-prod"]
  }
}


