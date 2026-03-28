#!/bin/bash

INSTANCES=(i-0bc7224cefecb2631 i-0e55b050edb2e00dc i-0a5ed79a950464996 i-04cc4cad09cfc935e i-0e85643ac2ba546e5 i-07b84b8ef596e1f8b i-00412445134fd2f92 i-0408de4a59d0dce07 i-0dc418652602afd51 i-0ae1da229897520ca i-00acdc6a1167ee7b4 i-084e91f48814a6970 i-0dee1e096cbfeccfa i-07325e3525d46a41f i-0fa49b85a85fbabc5 i-0b186983ae00073df i-01b44781b2023c0c9 i-045649cbd10ad108c)

for i in "${INSTANCES[@]}"; do
  echo "shutting down $i"
  aws ec2 stop-instances --instance-ids $i
done

echo "Shutting down SQL RDS instance"

aws rds stop-db-instance --db-instance-identifier aienedrelimsrds
aws rds stop-db-instance --db-instance-identifier aieneprdlimyrds-oc