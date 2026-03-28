resource "aws_efs_file_system" "efs" {

  creation_token                  = "${var.efs.creation_token}-${var.env.short}"
  performance_mode                = var.efs.performance_mode
  throughput_mode                 = var.efs.throughput_mode
  provisioned_throughput_in_mibps = var.efs.provisioned_throughput_in_mibps
  encrypted                       = var.efs.encrypted

  tags = {
    Name        = "${var.efs.creation_token}-${var.env.short}"
    Environment = var.env.full
  }

  lifecycle {
    prevent_destroy = true
  }
}
