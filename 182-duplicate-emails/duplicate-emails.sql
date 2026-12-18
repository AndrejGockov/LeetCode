-- Write your PostgreSQL query statement below
with cnt as (
    select email, count(email)
    from Person
    group by email
)

select email as "Email"
from cnt
where count > 1