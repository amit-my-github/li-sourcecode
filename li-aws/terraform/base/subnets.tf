# SUBNETS
module subnets {
  source = "../subnets"

  subnet = {
    vpc_id              = aws_vpc.vpc.id
    environment         = var.env.names
    availability_zones  = var.env.availability_zones
    cidr_blocks_private = var.env.cidr_blocks.private
    cidr_blocks_public  = var.env.cidr_blocks.public
  }
}
