-- Write your PostgreSQL query statement below
select d.name as "Department", e.name as "Employee", salary as "Salary"
from employee e
join Department d on d.id = e.departmentId
where e.salary = (
    select max(salary)
    from employee
    where departmentId = d.id
)
-- group by d.name