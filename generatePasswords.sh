echo "Generating passwords..."

chars='abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890!@#$%^&*'
n=12

for arg in "${@}"; do
    str=
    for ((i = 0; i < n; ++i)); do
        str+=${chars:RANDOM%${#chars}:1}
    done

   echo "$arg" >> passwords.tmp
   echo "$str" >> passwords.tmp
done

echo "Success!"