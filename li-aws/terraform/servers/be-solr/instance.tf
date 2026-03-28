# SOLR
resource "aws_instance" "be_solr" {
  count = var.instance.count

  ami                    = var.instance.be_solr.ami
  availability_zone      = var.instance.env.availability_zones[count.index]
  iam_instance_profile   = "LI-BE-SOLR-${upper(var.instance.env.names.short)}"
  instance_type          = var.instance.be_solr.instance_type
  key_name               = "bastion-${var.instance.env.names.single}"
  subnet_id              = var.instance.env.subnets.bke[count.index]
  vpc_security_group_ids = var.instance.vpc_security_group_ids

  root_block_device {
    delete_on_termination = var.instance.be_solr.delete_on_termination
    encrypted             = true
    volume_type           = "gp3"
    tags                  = var.instance.env.tmp_tag_fix
  }

  tags = {
    aws_env                = var.instance.env.names.short
    be                     = "solr"
    be_solr                = var.instance.env.names.single
    be_solr_node           = count.index + 1
    build_env              = var.instance.env.names.single
    Environment            = var.instance.env.names.full
    li                     = "be"
    li_be                  = var.instance.env.names.single
    li_hostname            = "${var.instance.li_hostname}-${var.instance.env.names.single}0${count.index + 1}"
    map-migrated           = var.instance.be_solr.map_migrated[count.index]
    Name                   = upper("${var.instance.be_solr.hostname}${count.index + 1}")
    OS                     = "linux"
    ec2_service_monitoring = "SLS"
  }
}

resource "null_resource" "be_solr" {
  count = var.instance.count

  depends_on = [
    aws_volume_attachment.data,
    aws_volume_attachment.logs
  ]

  triggers = {
    cluster_instance_ids = join(",", aws_instance.be_solr.*.id)
  }

  provisioner "local-exec" {
    command    = "ansible-playbook ../../ansible/configure_be_solr.yml --limit=tag_Name_${var.instance.hostname}${count.index + 1}"
    on_failure = continue
  }

}

resource "aws_lb_target_group_attachment" "lb_tg_attachment_server_group" {
  count = var.instance.count

  target_group_arn = var.instance.target_group_arn
  target_id        = element(split(",", join(",", aws_instance.be_solr.*.id)), count.index)
  port             = 8983
}



