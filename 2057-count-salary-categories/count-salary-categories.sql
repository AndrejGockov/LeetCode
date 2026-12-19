-- Write your PostgreSQL query statement below
with lowSalaries as(
    select 'Low Salary' as category, count(account_id) as "accounts_count"
    from accounts
    where income < 20000
),

averageSalaries as(
    select 'Average Salary' as category, count(account_id) as "accounts_count"
    from accounts
    where income >= 20000 and income <= 50000
),

highSalaries as(
    select 'High Salary' as category, count(account_id) as "accounts_count"
    from accounts
    where income > 50000
)

select * from highSalaries
union
select * from averageSalaries
union
select * from lowSalaries