# CONTENT MANAGER: IDX
resource "aws_instance" "be_cm_idx" {
  count = var.instance.count

  ami                    = var.instance.be_cm_idx.ami
  availability_zone      = var.instance.env.availability_zones[count.index]
  iam_instance_profile   = "LI-BE-CM-IDX-${upper(var.instance.env.names.short)}"
  instance_type          = var.instance.be_cm_idx.instance_type
  key_name               = "bastion-${var.instance.env.names.single}"
  subnet_id              = var.instance.env.subnets.bke[count.index]
  vpc_security_group_ids = var.instance.vpc_security_group_ids

  root_block_device {
    delete_on_termination = var.instance.be_cm_idx.delete_on_termination
    encrypted             = true
    tags                  = var.instance.env.tmp_tag_fix
    volume_type           = "gp3"
  }

  lifecycle {
    ignore_changes = [user_data]
  }

  tags = {
    aws_env                = var.instance.env.names.short
    be                     = "cm"
    be_cm                  = var.instance.env.names.single
    be_cm_idx              = var.instance.env.names.single
    be_cm_idx_node         = "${var.instance.env.names.single}0${count.index + 1}"
    build_env              = var.instance.env.names.single
    Environment            = var.instance.env.names.full
    li                     = "be"
    li_be                  = var.instance.env.names.single
    li_hostname            = "${var.instance.li_hostname}-${var.instance.env.names.single}0${count.index + 1}"
    map-migrated           = var.instance.be_cm_idx.map_migrated[count.index]
    Name                   = "${var.instance.be_cm_idx.hostname}${count.index + 1}"
    OS                     = "linux"
    ec2_service_monitoring = "BLS"
  }
}

resource "null_resource" "be_cm_idx" {
  count = var.instance.count

  depends_on = [
    aws_ebs_volume.data,
    aws_ebs_volume.linux_logs
  ]

  triggers = {
    cluster_instance_ids = join(",", aws_instance.be_cm_idx.*.id)
  }

  provisioner "local-exec" {
    command = "ansible-playbook ../../ansible/packer_be_cm.yml ../../ansible/configure_be_cm.yml --limit=tag_Name_${var.instance.hostname}${count.index + 1}"
    # on_failure = continue
  }

}

resource "aws_lb_target_group_attachment" "lb_tg_attachment" {
  count            = var.instance.count
  target_group_arn = var.instance.target_group_arn
  target_id        = element(split(",", join(",", aws_instance.be_cm_idx.*.id)), count.index)
  port             = 8181
}

