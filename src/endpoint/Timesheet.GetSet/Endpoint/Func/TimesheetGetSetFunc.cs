using GarageGroup.Infra;

namespace GarageGroup.Internal.Timesheet;

internal sealed partial class TimesheetSetGetFunc(ISqlQueryEntitySetSupplier sqlApi, bool activeEmployeesOnly = false) : ITimesheetSetGetFunc;
