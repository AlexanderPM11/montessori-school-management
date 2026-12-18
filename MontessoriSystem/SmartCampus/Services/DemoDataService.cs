using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MontessoriSystem.Core.Application.Enums;
using MontessoriSystem.Core.Domain.Entities;
using MontessoriSystem.Infrastructure.Identity.Entities;
using MontessoriSystem.Infrastructure.Identity.Seeds;
using MontessoriSystem.Infrastructure.Persistence.Contexts;

namespace SmartCampus.Services
{
    public class DemoDataService
    {
        private const string DemoPassword = "123Pass$$word!";
        private const string AdminEmail = "ejemplo.correo.01.admin@ejemplo.com";
        private const string AdminUserName = "ejemplo.correo.01.admin";
        private const string DemoInstitutionName = "Centro Educativo de Ejemplo";

        private static readonly string[] PreprimaryReportGrades =
        {
            "Párvulo I", "Párvulo II", "Párvulo III", "Pre-Kinder", "Kinder", "Preprimaria"
        };

        private static readonly string[] PrimaryReportGrades =
        {
            "Segundo", "Tercero", "Cuarto", "Quinto", "Sexto", "Primero Secundaria"
        };

        private static readonly string[] PreprimaryPeriods =
        {
            "1ro. Agosto - Diciembre", "2do. Enero - Marzo", "3ro. Abril - Junio"
        };

        private static readonly string[] PrimaryPeriods =
        {
            "Agosto - Octubre", "Noviembre - Enero", "Febrero - Marzo", "Abril - Junio"
        };

        private static readonly string[] PreprimaryStates = { "Logrado", "En Proceso", "Iniciando" };

        private static readonly string[] AllGradeNames =
        {
            "Infante", "Párvulo I", "Párvulo II", "Párvulo III", "Pre-Kinder", "Kinder", "Preprimaria",
            "Primero", "Segundo", "Tercero", "Cuarto", "Quinto", "Sexto",
            "Primero Secundaria", "Segundo Secundaria", "Tercero Secundaria", "Cuarto Secundaria",
            "Quinto Secundaria", "Sexto Secundaria"
        };

        private static readonly (string Code, string Name, string Description)[] DemoSubjects =
        {
            ("LENESP", "Lengua Española", "Asignatura de ejemplo: Lengua Española."),
            ("MAT", "Matemática", "Asignatura de ejemplo: Matemática."),
            ("CIESOC", "Ciencias Sociales", "Asignatura de ejemplo: Ciencias Sociales."),
            ("CIEDELANAT", "Ciencias de la Naturaleza", "Asignatura de ejemplo: Ciencias de la Naturaleza."),
            ("EDUFIS", "Educación Física", "Asignatura de ejemplo: Educación Física."),
            ("FORINTHUMYREL", "Formación Integral Humana y Religiosa", "Asignatura de ejemplo: Formación Integral Humana y Religiosa."),
            ("EDUART", "Educación Artística", "Asignatura de ejemplo: Educación Artística."),
            ("ING", "Lengua Extranjera (Inglés)", "Asignatura de ejemplo: Lengua Extranjera (Inglés)."),
            ("FRA", "Lenguas Extranjeras (Francés)", "Asignatura de ejemplo: Lenguas Extranjeras (Francés).")
        };

        private static readonly (string UserName, string Email, string LastName, string Phone, string Address, string Identification)[] DemoTeachers =
        {
            ("ejemplo.correo.07.profesor", "ejemplo.correo.07.profesor@ejemplo.com", "Correo 07 Profesor", "809-000-0007", "Dirección de ejemplo 07", "000-000000-0007"),
            ("ejemplo.correo.08.profesor", "ejemplo.correo.08.profesor@ejemplo.com", "Correo 08 Profesor", "809-000-0008", "Dirección de ejemplo 08", "000-000000-0008"),
            ("ejemplo.correo.09.profesor", "ejemplo.correo.09.profesor@ejemplo.com", "Correo 09 Profesor", "809-000-0009", "Dirección de ejemplo 09", "000-000000-0009"),
            ("ejemplo.correo.10.profesor", "ejemplo.correo.10.profesor@ejemplo.com", "Correo 10 Profesor", "809-000-0010", "Dirección de ejemplo 10", "000-000000-0010")
        };

        private static readonly (string UserName, string Email, string LastName, int Gender, string Phone, string Address, string Identification)[] DemoParents =
        {
            ("ejemplo.correo.11.padre", "ejemplo.correo.11.padre@ejemplo.com", "Correo 11 Padre", 1, "809-000-0011", "Dirección de ejemplo 11", "000-000000-0011"),
            ("ejemplo.correo.12.padre", "ejemplo.correo.12.padre@ejemplo.com", "Correo 12 Padre", 1, "809-000-0012", "Dirección de ejemplo 12", "000-000000-0012"),
            ("ejemplo.correo.13.padre", "ejemplo.correo.13.padre@ejemplo.com", "Correo 13 Padre", 1, "809-000-0013", "Dirección de ejemplo 13", "000-000000-0013"),
            ("ejemplo.correo.14.madre", "ejemplo.correo.14.madre@ejemplo.com", "Correo 14 Madre", 0, "809-000-0014", "Dirección de ejemplo 14", "000-000000-0014"),
            ("ejemplo.correo.15.madre", "ejemplo.correo.15.madre@ejemplo.com", "Correo 15 Madre", 0, "809-000-0015", "Dirección de ejemplo 15", "000-000000-0015"),
            ("ejemplo.correo.16.madre", "ejemplo.correo.16.madre@ejemplo.com", "Correo 16 Madre", 0, "809-000-0016", "Dirección de ejemplo 16", "000-000000-0016")
        };

        private static readonly (string Name, string TypeName, string[] GradeNames, int TeacherIndex, string Location, int Capacity)[] DemoRooms =
        {
            ("Aula de Inicial - Ejemplo", "Inicial",
                new[] { "Infante", "Párvulo I", "Párvulo II", "Párvulo III", "Pre-Kinder", "Kinder", "Preprimaria" },
                0, "Edificio de ejemplo, primer nivel", 25),
            ("Aula de Primaria A - Ejemplo", "Primaria",
                new[] { "Primero", "Segundo", "Tercero" },
                1, "Edificio de ejemplo, segundo nivel", 30),
            ("Aula de Primaria B - Ejemplo", "Primaria",
                new[] { "Cuarto", "Quinto", "Sexto" },
                2, "Edificio de ejemplo, segundo nivel", 30),
            ("Aula de Secundaria - Ejemplo", "Secundaria",
                new[] { "Primero Secundaria", "Segundo Secundaria", "Tercero Secundaria", "Cuarto Secundaria", "Quinto Secundaria", "Sexto Secundaria" },
                3, "Edificio de ejemplo, tercer nivel", 35)
        };

        private static readonly string[] SeedUserEmails =
        {
            "ejemplo.correo.01.admin@ejemplo.com",
            "ejemplo.correo.02.basico@ejemplo.com",
            "ejemplo.correo.03.frontend@ejemplo.com",
            "ejemplo.correo.04.superadmin@ejemplo.com",
            "ejemplo.correo.05.superadmin@ejemplo.com",
            "ejemplo.correo.06.superadmin@ejemplo.com",
            "ejemplo.correo.07.profesor@ejemplo.com"
        };

        private readonly ApplicationContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public DemoDataService(
            ApplicationContext context,
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            _context = context;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task<string> PopulateAsync()
        {
            await EnsureRolesAndSeedUsersAsync();

            var admin = await _userManager.FindByEmailAsync(AdminEmail)
                ?? await _userManager.FindByNameAsync(AdminUserName);
            if (admin == null)
            {
                throw new InvalidOperationException("No se encontró el usuario administrador de ejemplo.");
            }

            var institution = await UpsertInstitutionAsync(admin.Id);
            var linkedUserIds = await LinkSeedUsersAsync(institution.Id, admin.Id);

            var teachers = new List<ApplicationUser>();
            foreach (var teacher in DemoTeachers)
            {
                var user = await UpsertDemoUserAsync(
                    teacher.UserName,
                    teacher.Email,
                    "Ejemplo",
                    teacher.LastName,
                    1,
                    Roles.Profesor.ToString(),
                    teacher.Phone,
                    teacher.Address,
                    teacher.Identification,
                    admin.Id,
                    institution.Id);
                teachers.Add(user);
                linkedUserIds.Add(user.Id);
            }

            var parents = new List<(ApplicationUser User, bool IsFather)>();
            foreach (var parent in DemoParents)
            {
                var user = await UpsertDemoUserAsync(
                    parent.UserName,
                    parent.Email,
                    "Ejemplo",
                    parent.LastName,
                    parent.Gender,
                    Roles.Padre_Tutor.ToString(),
                    parent.Phone,
                    parent.Address,
                    parent.Identification,
                    admin.Id,
                    institution.Id);
                parents.Add((user, parent.Gender == 1));
                linkedUserIds.Add(user.Id);
            }

            var fathers = parents.Where(p => p.IsFather).Select(p => p.User).ToList();
            var mothers = parents.Where(p => !p.IsFather).Select(p => p.User).ToList();

            var subjectByCode = await EnsureSubjectsAsync(institution.Id);
            var subjects = DemoSubjects.Select(s => subjectByCode[s.Code]).ToList();
            var subjectsByCode = DemoSubjects.ToDictionary(s => s.Code, s => subjectByCode[s.Code]);

            var grades = await EnsureGradesAsync(institution.Id);
            var gradeByName = grades
                .GroupBy(g => g.Name, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);

            var typeRegisterByName = await EnsureTypeRegistersAsync();
            var nationalityId = await _context.Nationality.OrderBy(x => x.Id).Select(x => (int?)x.Id).FirstOrDefaultAsync();
            var relationshipPersonId = await _context.RelationshipPerson.OrderBy(x => x.Id).Select(x => (int?)x.Id).FirstOrDefaultAsync();

            var rooms = await UpsertRoomsAsync(institution.Id, teachers, typeRegisterByName);
            var groups = await UpsertGroupsAsync(rooms, gradeByName);
            await UpsertTeachingPeriodsAsync(institution.Id);
            await UpsertRoomTeachersAndSchedulesAsync(rooms, subjects, teachers);
            await UpsertInstitutionUsersAsync(institution.Id, linkedUserIds);
            await LinkTeachersToRoomsAsync(teachers, rooms);

            var demoStudentEntries = await UpsertStudentsAsync(
                institution.Id,
                rooms,
                gradeByName,
                typeRegisterByName,
                fathers,
                mothers,
                nationalityId,
                relationshipPersonId);

            await UpsertAttendanceAsync(demoStudentEntries);
            await UpsertEvaluationsAsync(demoStudentEntries, subjects, subjectsByCode);
            await MarkInitDataReadyAsync();

            return $"Datos de ejemplo cargados correctamente: {rooms.Count} salones, {demoStudentEntries.Count} estudiantes y {subjects.Count} asignaturas.";
        }

        private async Task EnsureRolesAndSeedUsersAsync()
        {
            foreach (var roleName in Enum.GetNames(typeof(Roles)))
            {
                await EnsureRoleAsync(roleName);
            }

            await DefaultBasicUser.SeedAsync(_userManager);
            await AdminUser.SeedAsync(_userManager);
            await SuperAdminUser.SeedAsync(_userManager);
            await SuperAdminUser2.SeedAsync(_userManager);
            await SuperAdminUser3.SeedAsync(_userManager);
            await TeacherDefault.SeedAsync(_userManager);
            await SuperAdminFrontend.SeedAsync(_userManager);
        }

        private async Task EnsureRoleAsync(string roleName)
        {
            if (await _roleManager.RoleExistsAsync(roleName))
            {
                return;
            }

            var result = await _roleManager.CreateAsync(new IdentityRole(roleName));
            if (!result.Succeeded)
            {
                throw new InvalidOperationException(
                    $"No se pudo crear el rol {roleName}: {string.Join(", ", result.Errors.Select(e => e.Description))}");
            }
        }

        private async Task<EducationalInstitution> UpsertInstitutionAsync(string adminId)
        {
            var province = await _context.ProvinceDom
                .FirstOrDefaultAsync(p => p.Name == "Distrito Nacional")
                ?? await _context.ProvinceDom.OrderBy(p => p.Id).FirstOrDefaultAsync();

            if (province == null)
            {
                province = new ProvinceDom { Name = "Distrito Nacional" };
                _context.ProvinceDom.Add(province);
                await _context.SaveChangesAsync();
            }

            var institution = await _context.EducationalInstitution
                .OrderBy(i => i.Id)
                .FirstOrDefaultAsync();

            if (institution == null)
            {
                institution = new EducationalInstitution();
                _context.EducationalInstitution.Add(institution);
            }

            institution.Name = DemoInstitutionName;
            institution.Address = "Dirección de ejemplo 01, Santo Domingo";
            institution.NameMunicipality = "Distrito Nacional";
            institution.Phone = "809-000-0100";
            institution.Mobile = "809-000-0101";
            institution.IdRector = adminId;
            institution.IdCordinator = adminId;
            institution.IdSecretary = adminId;
            institution.AcademicResolution = "Resolución académica de ejemplo 001";
            institution.EducationalRegistry = "Registro educativo de ejemplo 001";
            institution.Website = "https://ejemplo.com";
            institution.Session = "Matutina";
            institution.Regional = "Regional de ejemplo 01";
            institution.District = "Distrito de ejemplo 01";
            institution.IsMainSchool = true;
            institution.IdProvinceDom = province.Id;
            institution.IdUser = adminId;
            institution.UserAssignmentId = adminId;

            await _context.SaveChangesAsync();
            return institution;
        }

        private async Task<List<string>> LinkSeedUsersAsync(int institutionId, string adminId)
        {
            var linkedUserIds = new List<string>();

            foreach (var email in SeedUserEmails)
            {
                var user = await _userManager.FindByEmailAsync(email);
                if (user == null)
                {
                    continue;
                }

                user.InstitutionId = institutionId;
                user.InstitutionIdPrincipal = institutionId;
                user.IdUserCreator = adminId;
                user.Tel = string.IsNullOrWhiteSpace(user.PhoneNumber) ? user.Tel : user.PhoneNumber;
                if (user.DateBirth == default)
                {
                    user.DateBirth = new DateTime(1985, 1, 1);
                }

                await UpdateUserOrThrowAsync(user);
                linkedUserIds.Add(user.Id);
            }

            return linkedUserIds;
        }

        private async Task<ApplicationUser> UpsertDemoUserAsync(
            string userName,
            string email,
            string firstName,
            string lastName,
            int gender,
            string roleName,
            string phone,
            string address,
            string identification,
            string creatorId,
            int institutionId)
        {
            await EnsureRoleAsync(roleName);

            var user = await _userManager.FindByEmailAsync(email)
                ?? await _userManager.FindByNameAsync(userName);

            if (user == null)
            {
                user = new ApplicationUser
                {
                    UserName = userName,
                    Email = email,
                    EmailConfirmed = true,
                    PhoneNumber = phone,
                    PhoneNumberConfirmed = true,
                    FirstName = firstName,
                    LastName = lastName,
                    DateBirth = new DateTime(1985, 1, 1),
                    Gender = gender,
                    Addres = address,
                    Estado = true,
                    Statu = true,
                    Tel = phone,
                    IdentificationId = identification,
                    IdUserCreator = creatorId,
                    InstitutionId = institutionId,
                    InstitutionIdPrincipal = institutionId
                };

                var createResult = await _userManager.CreateAsync(user, DemoPassword);
                if (!createResult.Succeeded)
                {
                    throw new InvalidOperationException(
                        $"No se pudo crear el usuario de ejemplo {email}: {string.Join(", ", createResult.Errors.Select(e => e.Description))}");
                }
            }
            else
            {
                user.UserName = userName;
                user.Email = email;
                user.EmailConfirmed = true;
                user.PhoneNumber = phone;
                user.PhoneNumberConfirmed = true;
                user.FirstName = firstName;
                user.LastName = lastName;
                if (user.DateBirth == default)
                {
                    user.DateBirth = new DateTime(1985, 1, 1);
                }
                user.Gender = gender;
                user.Addres = address;
                user.Estado = true;
                user.Statu = true;
                user.Tel = phone;
                user.IdentificationId = identification;
                user.IdUserCreator = creatorId;
                user.InstitutionId = institutionId;
                user.InstitutionIdPrincipal = institutionId;

                await UpdateUserOrThrowAsync(user);
            }

            if (!await _userManager.IsInRoleAsync(user, roleName))
            {
                var roleResult = await _userManager.AddToRoleAsync(user, roleName);
                if (!roleResult.Succeeded)
                {
                    throw new InvalidOperationException(
                        $"No se pudo asignar el rol {roleName} al usuario de ejemplo {email}: {string.Join(", ", roleResult.Errors.Select(e => e.Description))}");
                }
            }

            return user;
        }

        private async Task UpdateUserOrThrowAsync(ApplicationUser user)
        {
            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                throw new InvalidOperationException(
                    $"No se pudo actualizar el usuario de ejemplo {user.Email}: {string.Join(", ", result.Errors.Select(e => e.Description))}");
            }
        }

        private async Task<Dictionary<string, Suject>> EnsureSubjectsAsync(int institutionId)
        {
            var subjects = await _context.Suject.ToListAsync();

            foreach (var definition in DemoSubjects)
            {
                var subject = subjects.FirstOrDefault(s =>
                    string.Equals(s.Code, definition.Code, StringComparison.OrdinalIgnoreCase));

                if (subject == null)
                {
                    subject = new Suject
                    {
                        Code = definition.Code,
                        Name = definition.Name,
                        Description = definition.Description,
                        IdEducationalInsti = institutionId
                    };
                    _context.Suject.Add(subject);
                    subjects.Add(subject);
                }
            }

            await _context.SaveChangesAsync();
            return DemoSubjects.ToDictionary(
                definition => definition.Code,
                definition => subjects.First(subject =>
                    string.Equals(subject.Code, definition.Code, StringComparison.OrdinalIgnoreCase)),
                StringComparer.OrdinalIgnoreCase);
        }

        private async Task<List<Grade>> EnsureGradesAsync(int institutionId)
        {
            var grades = await _context.Grade.ToListAsync();

            foreach (var gradeName in AllGradeNames)
            {
                var grade = grades.FirstOrDefault(g =>
                    string.Equals(g.Name, gradeName, StringComparison.OrdinalIgnoreCase));

                if (grade == null)
                {
                    grade = new Grade
                    {
                        Name = gradeName,
                        Description = $"Grado de ejemplo: {gradeName}",
                        IdEducationalInsti = institutionId
                    };
                    _context.Grade.Add(grade);
                    grades.Add(grade);
                }
            }

            await _context.SaveChangesAsync();
            return grades
                .Where(g => AllGradeNames.Any(n => string.Equals(n, g.Name, StringComparison.OrdinalIgnoreCase)))
                .GroupBy(g => g.Name, StringComparer.OrdinalIgnoreCase)
                .Select(g => g.First())
                .ToList();
        }

        private async Task<Dictionary<string, TypeRegister>> EnsureTypeRegistersAsync()
        {
            var typeRegisters = await _context.TypeRegister.ToListAsync();
            var definitions = new (string Name, int MinAge, int MaxAge)[]
            {
                ("Inicial", 1, 5),
                ("Primaria", 6, 11),
                ("Secundaria", 12, 18)
            };

            foreach (var definition in definitions)
            {
                var typeRegister = typeRegisters.FirstOrDefault(t =>
                    string.Equals(t.Name, definition.Name, StringComparison.OrdinalIgnoreCase));

                if (typeRegister == null)
                {
                    typeRegister = new TypeRegister
                    {
                        Name = definition.Name,
                        Description = $"Nivel educativo de ejemplo: {definition.Name}",
                        MinAge = definition.MinAge,
                        MaxAge = definition.MaxAge
                    };
                    _context.TypeRegister.Add(typeRegister);
                    typeRegisters.Add(typeRegister);
                }
            }

            await _context.SaveChangesAsync();
            return typeRegisters
                .Where(t => definitions.Any(d => string.Equals(d.Name, t.Name, StringComparison.OrdinalIgnoreCase)))
                .GroupBy(t => t.Name, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);
        }

        private async Task<List<(DemoRoomDefinition Definition, Room Room)>> UpsertRoomsAsync(
            int institutionId,
            List<ApplicationUser> teachers,
            Dictionary<string, TypeRegister> typeRegisterByName)
        {
            var existingRooms = await _context.Room.ToListAsync();
            var result = new List<(DemoRoomDefinition Definition, Room Room)>();

            foreach (var definition in DemoRooms.Select(d => new DemoRoomDefinition
            {
                Name = d.Name,
                TypeName = d.TypeName,
                GradeNames = d.GradeNames,
                TeacherIndex = d.TeacherIndex,
                Location = d.Location,
                Capacity = d.Capacity
            }))
            {
                var room = existingRooms.FirstOrDefault(r =>
                    string.Equals(r.Name, definition.Name, StringComparison.OrdinalIgnoreCase));

                if (room == null)
                {
                    room = new Room();
                    _context.Room.Add(room);
                    existingRooms.Add(room);
                }

                room.Name = definition.Name;
                room.Capacity = definition.Capacity;
                room.Description = $"Salón de ejemplo para el nivel {definition.TypeName}.";
                room.Location = definition.Location;
                room.IdEducationalInsti = institutionId;
                room.IdTypeRegisters = typeRegisterByName[definition.TypeName].Id.ToString();
                room.IdTeacherLead = teachers[definition.TeacherIndex].Id;

                result.Add((definition, room));
            }

            await _context.SaveChangesAsync();
            return result;
        }

        private async Task<List<(string Name, GroupCenter Group, GroupGrade? GroupGrade)>> UpsertGroupsAsync(
            List<(DemoRoomDefinition Definition, Room Room)> rooms,
            Dictionary<string, Grade> gradeByName)
        {
            var existingGroups = await _context.GroupCenter.ToListAsync();
            var groups = new List<(GroupCenter Group, DemoGradeDefinition Definition)>();

            foreach (var (roomDefinition, room) in rooms)
            {
                foreach (var gradeName in roomDefinition.GradeNames)
                {
                    var groupName = $"Grupo de ejemplo - {gradeName}";
                    var group = existingGroups.FirstOrDefault(g =>
                        string.Equals(g.Name, groupName, StringComparison.OrdinalIgnoreCase));

                    if (group == null)
                    {
                        group = new GroupCenter();
                        _context.GroupCenter.Add(group);
                        existingGroups.Add(group);
                    }

                    group.Name = groupName;
                    group.Description = $"Grupo de demostración para {gradeName} en {room.Name}.";
                    group.IdRoom = room.Id;

                    groups.Add((group, new DemoGradeDefinition
                    {
                        GradeName = gradeName,
                        Grade = gradeByName[gradeName]
                    }));
                }
            }

            await _context.SaveChangesAsync();

            var existingGroupGrades = await _context.GroupGrade.ToListAsync();
            var result = new List<(string Name, GroupCenter Group, GroupGrade? GroupGrade)>();

            foreach (var (group, definition) in groups)
            {
                var groupGrade = existingGroupGrades.FirstOrDefault(gg =>
                    gg.GroupId == group.Id && gg.GradeId == definition.Grade.Id);

                if (groupGrade == null)
                {
                    groupGrade = new GroupGrade
                    {
                        GroupId = group.Id,
                        GradeId = definition.Grade.Id
                    };
                    _context.GroupGrade.Add(groupGrade);
                    existingGroupGrades.Add(groupGrade);
                }

                result.Add((definition.GradeName, group, groupGrade));
            }

            await _context.SaveChangesAsync();
            return result;
        }

        private async Task UpsertTeachingPeriodsAsync(int institutionId)
        {
            var year = DateTime.Now.Year;
            var definitions = new (string Name, string Description, DateTime Start, DateTime End)[]
            {
                ("Período de ejemplo 1", "Agosto - Octubre", new DateTime(year, 8, 17), new DateTime(year, 10, 30)),
                ("Período de ejemplo 2", "Noviembre - Enero", new DateTime(year, 11, 2), new DateTime(year + 1, 1, 29)),
                ("Período de ejemplo 3", "Febrero - Marzo", new DateTime(year + 1, 2, 2), new DateTime(year + 1, 3, 31)),
                ("Período de ejemplo 4", "Abril - Junio", new DateTime(year + 1, 4, 6), new DateTime(year + 1, 6, 30))
            };

            var existingPeriods = await _context.SelectivePeriod
                .Where(p => p.IdEducationalInsti == institutionId)
                .ToListAsync();

            foreach (var definition in definitions)
            {
                var period = existingPeriods.FirstOrDefault(p =>
                    string.Equals(p.Name, definition.Name, StringComparison.OrdinalIgnoreCase));

                if (period == null)
                {
                    period = new TeachingPeriods
                    {
                        IdEducationalInsti = institutionId
                    };
                    _context.SelectivePeriod.Add(period);
                    existingPeriods.Add(period);
                }

                period.Name = definition.Name;
                period.Description = $"Período de ejemplo: {definition.Description}.";
                period.DateInit = definition.Start;
                period.DateFinish = definition.End;
                period.IdEducationalInsti = institutionId;
            }

            await _context.SaveChangesAsync();
        }

        private async Task UpsertRoomTeachersAndSchedulesAsync(
            List<(DemoRoomDefinition Definition, Room Room)> rooms,
            List<Suject> subjects,
            List<ApplicationUser> teachers)
        {
            var existingRoomTeachers = await _context.RoomTeacher.ToListAsync();
            var existingRoomSchedules = await _context.RoomSchedule.ToListAsync();

            foreach (var (definition, room) in rooms)
            {
                var teacherId = teachers[definition.TeacherIndex].Id;

                for (var index = 0; index < subjects.Count; index++)
                {
                    var subject = subjects[index];

                    var roomTeacher = existingRoomTeachers.FirstOrDefault(rt =>
                        rt.IdRoom == room.Id && rt.IdSuject == subject.Id);

                    if (roomTeacher == null)
                    {
                        roomTeacher = new RoomTeacher
                        {
                            IdRoom = room.Id,
                            IdSuject = subject.Id,
                            IdTeacher = teacherId
                        };
                        _context.RoomTeacher.Add(roomTeacher);
                        existingRoomTeachers.Add(roomTeacher);
                    }
                    else
                    {
                        roomTeacher.IdTeacher = teacherId;
                    }

                    var schedule = existingRoomSchedules.FirstOrDefault(rs =>
                        rs.IdRoom == room.Id && rs.IdSubject == subject.Id);

                    if (schedule == null)
                    {
                        schedule = new RoomSchedule
                        {
                            IdRoom = room.Id,
                            IdSubject = subject.Id
                        };
                        _context.RoomSchedule.Add(schedule);
                        existingRoomSchedules.Add(schedule);
                    }

                    var startHour = 8 + (index % 6);
                    schedule.IdTeacher = teacherId;
                    schedule.InitDate = $"{startHour:00}:00 AM";
                    schedule.FinishDate = $"{startHour + 1:00}:00 AM";
                }
            }

            await _context.SaveChangesAsync();
        }

        private async Task UpsertInstitutionUsersAsync(int institutionId, List<string> userIds)
        {
            var existingLinks = await _context.InstitutionalCenterUsers
                .Where(x => x.CenterId == institutionId)
                .ToListAsync();

            foreach (var userId in userIds.Distinct())
            {
                if (existingLinks.Any(x => x.UserId == userId))
                {
                    continue;
                }

                var link = new InstitutionalCenterUsers
                {
                    CenterId = institutionId,
                    UserId = userId
                };
                _context.InstitutionalCenterUsers.Add(link);
                existingLinks.Add(link);
            }

            await _context.SaveChangesAsync();
        }

        private async Task LinkTeachersToRoomsAsync(
            List<ApplicationUser> teachers,
            List<(DemoRoomDefinition Definition, Room Room)> rooms)
        {
            foreach (var teacherIndex in DemoRooms.Select(r => r.TeacherIndex).Distinct())
            {
                var teacher = teachers[teacherIndex];
                var roomIds = rooms
                    .Where(r => r.Definition.TeacherIndex == teacherIndex)
                    .Select(r => r.Room.Id)
                    .Distinct()
                    .OrderBy(id => id)
                    .ToList();

                teacher.IdsRoom = string.Join(",", roomIds);
                await UpdateUserOrThrowAsync(teacher);
            }
        }

        private async Task<List<DemoStudentEntry>> UpsertStudentsAsync(
            int institutionId,
            List<(DemoRoomDefinition Definition, Room Room)> rooms,
            Dictionary<string, Grade> gradeByName,
            Dictionary<string, TypeRegister> typeRegisterByName,
            List<ApplicationUser> fathers,
            List<ApplicationUser> mothers,
            int? nationalityId,
            int? relationshipPersonId)
        {
            var existingStudents = await _context.Students.ToListAsync();
            var entries = new List<DemoStudentEntry>();
            var number = 1;
            var year = DateTime.Now.Year;

            foreach (var (roomDefinition, room) in rooms)
            {
                var typeRegister = typeRegisterByName[roomDefinition.TypeName];

                foreach (var gradeName in roomDefinition.GradeNames)
                {
                    var grade = gradeByName[gradeName];
                    var age = GetDemoAge(gradeName);
                    var code = $"EJ-{number:00}";
                    var student = existingStudents.FirstOrDefault(s =>
                        string.Equals(s.Code, code, StringComparison.OrdinalIgnoreCase));

                    if (student == null)
                    {
                        student = new Student();
                        _context.Students.Add(student);
                        existingStudents.Add(student);
                    }

                    var father = fathers[(number - 1) % fathers.Count];
                    var mother = mothers[(number - 1) % mothers.Count];

                    student.Code = code;
                    student.Name = "Ejemplo";
                    student.Lastname = $"Estudiante {number:00}";
                    student.Sexo = number % 2 == 0 ? "1" : "0";
                    student.Age = age;
                    student.BornDate = new DateTime(year - age, 5, 15).ToString("yyyy-MM-dd");
                    student.Direction = $"Dirección de ejemplo {number:00}";
                    student.Tel = $"809-000-{3000 + number:0000}";
                    student.TelFather = father.PhoneNumber;
                    student.TelMother = mother.PhoneNumber;
                    student.Estado = "Activo";
                    student.Email = $"estudiante.ejemplo.{number:00}@ejemplo.com";
                    student.Book = $"Libro {number:00}";
                    student.Folio = $"Folio {number:00}";
                    student.RelationPersonLiveWith = relationshipPersonId?.ToString();
                    student.CarriedPreprimary = roomDefinition.TypeName == "Inicial";
                    student.NEAE = "Ninguna";
                    student.DiseasesAllergic = "Ninguna";
                    student.MedicinesUse = "Ninguno";
                    student.EmergencyPerson = $"Familiar de ejemplo {number:00}";
                    student.EmergencyTel = $"809-000-{4000 + number:0000}";
                    student.IdNacionality = nationalityId;
                    student.NumberSiblings = 1;
                    student.AgesSiblings = age.ToString();
                    student.PlaceBetweenSiblings = 1;
                    student.DoctorPediatrician = "Doctor de ejemplo";
                    student.IdInstitu = institutionId;
                    student.IdRoom = room.Id;
                    student.IdTypeRegister = typeRegister.Id;
                    student.IdGrade = grade.Id;
                    student.IdFather = father.Id;
                    student.IdMother = mother.Id;

                    entries.Add(new DemoStudentEntry
                    {
                        Student = student,
                        Grade = grade,
                        GradeName = gradeName,
                        Room = room,
                        Number = number
                    });

                    number++;
                }
            }

            await _context.SaveChangesAsync();
            return entries;
        }

        private async Task UpsertAttendanceAsync(List<DemoStudentEntry> entries)
        {
            var studentIds = entries.Select(e => e.Student.Id).ToList();
            var existingAttendance = await _context.Attendance
                .Where(a => studentIds.Contains(a.IdStudent))
                .ToListAsync();

            var today = DateTime.Today;

            foreach (var entry in entries)
            {
                for (var offset = 0; offset < 5; offset++)
                {
                    var date = today.AddDays(-offset);
                    var attendance = existingAttendance.FirstOrDefault(a =>
                        a.IdStudent == entry.Student.Id &&
                        a.IdRoom == entry.Room.Id &&
                        a.Date.Date == date.Date);

                    if (attendance == null)
                    {
                        attendance = new Attendance
                        {
                            IdStudent = entry.Student.Id,
                            IdRoom = entry.Room.Id,
                            Date = date
                        };
                        _context.Attendance.Add(attendance);
                        existingAttendance.Add(attendance);
                    }

                    var mode = (entry.Number + offset) % 6;
                    attendance.Date = date;
                    attendance.IdSuject = null;
                    attendance.IsPresent = mode >= 2;
                    attendance.IsDelay = mode == 0;
                    attendance.IsAbsent = mode == 1;
                    attendance.IsExcuse = mode == 4 && offset % 2 == 0;
                    if (attendance.IsPresent == true && attendance.IsExcuse == true)
                    {
                        attendance.IsPresent = false;
                    }

                    attendance.Observation = attendance.IsAbsent == true
                        ? "Ausencia de ejemplo"
                        : attendance.IsDelay == true
                            ? "Tardanza de ejemplo"
                            : attendance.IsExcuse == true
                                ? "Excusa de ejemplo"
                                : "Asistencia de ejemplo";
                }
            }

            await _context.SaveChangesAsync();
        }

        private async Task UpsertEvaluationsAsync(
            List<DemoStudentEntry> entries,
            List<Suject> subjects,
            Dictionary<string, Suject> subjectsByCode)
        {
            var year = DateTime.Now.Year;
            var studentIds = entries.Select(e => e.Student.Id).ToList();
            var indicators = await _context.AchievementIndicators.AsNoTracking().ToListAsync();

            var existingPeriodEvaluations = await _context.EvaluationsPeriod
                .Where(x => studentIds.Contains(x.IdStudent))
                .ToListAsync();
            var periodEvaluationLookup = new Dictionary<string, EvaluationsPeriod>();
            foreach (var item in existingPeriodEvaluations)
            {
                periodEvaluationLookup[PeriodEvaluationKey(item)] = item;
            }

            var existingCalificationEvaluations = await _context.EvaluationsPeriodWithCalification
                .Where(x => studentIds.Contains(x.IdStudent))
                .ToListAsync();
            var calificationEvaluationLookup = new Dictionary<string, EvaluationsPeriodWithCalification>();
            foreach (var item in existingCalificationEvaluations)
            {
                calificationEvaluationLookup[CalificationEvaluationKey(item)] = item;
            }

            var existingComments = await _context.ObservationCommentEvaluation
                .Where(x => studentIds.Contains(x.IdStudent))
                .ToListAsync();
            var commentLookup = new Dictionary<string, ObservationCommentEvaluation>();
            foreach (var item in existingComments)
            {
                commentLookup[CommentKey(item)] = item;
            }

            foreach (var entry in entries)
            {
                var gradeIndicators = indicators
                    .Where(i => string.Equals(i.AssociatedGrades, entry.GradeName, StringComparison.OrdinalIgnoreCase))
                    .ToList();

                var isPreprimary = PreprimaryReportGrades.Contains(entry.GradeName, StringComparer.OrdinalIgnoreCase);
                var isPrimary = PrimaryReportGrades.Contains(entry.GradeName, StringComparer.OrdinalIgnoreCase);

                if (isPreprimary)
                {
                    for (var periodIndex = 0; periodIndex < PreprimaryPeriods.Length; periodIndex++)
                    {
                        var period = PreprimaryPeriods[periodIndex];
                        for (var indicatorIndex = 0; indicatorIndex < gradeIndicators.Count; indicatorIndex++)
                        {
                            var indicator = gradeIndicators[indicatorIndex];
                            var key = PeriodEvaluationKey(entry.Student.Id, period, year, indicator.Id);

                            if (!periodEvaluationLookup.TryGetValue(key, out var evaluation))
                            {
                                evaluation = new EvaluationsPeriod
                                {
                                    IdStudent = entry.Student.Id,
                                    IdAchievementIndicator = indicator.Id
                                };
                                _context.EvaluationsPeriod.Add(evaluation);
                                periodEvaluationLookup[key] = evaluation;
                            }

                            evaluation.Periodo = period;
                            evaluation.Estado = PreprimaryStates[(indicatorIndex + periodIndex) % PreprimaryStates.Length];
                            evaluation.Year = year;
                            evaluation.GradeStudent = entry.GradeName;
                            evaluation.IdStudent = entry.Student.Id;
                            evaluation.IdAchievementIndicator = indicator.Id;
                        }
                    }
                }
                else if (isPrimary)
                {
                    for (var subjectIndex = 0; subjectIndex < subjects.Count; subjectIndex++)
                    {
                        var subject = subjects[subjectIndex];
                        var subjectIndicators = gradeIndicators
                            .Where(i => string.Equals(i.CodeSubject, subject.Code, StringComparison.OrdinalIgnoreCase))
                            .ToList();

                        for (var periodIndex = 0; periodIndex < PrimaryPeriods.Length; periodIndex++)
                        {
                            var period = PrimaryPeriods[periodIndex];

                            for (var indicatorIndex = 0; indicatorIndex < subjectIndicators.Count; indicatorIndex++)
                            {
                                var indicator = subjectIndicators[indicatorIndex];
                                var key = CalificationEvaluationKey(entry.Student.Id, period, year, subject.Id, indicator.Id);

                                if (!calificationEvaluationLookup.TryGetValue(key, out var evaluation))
                                {
                                    evaluation = new EvaluationsPeriodWithCalification
                                    {
                                        IdStudent = entry.Student.Id,
                                        IdSubject = subject.Id,
                                        IdAchievementIndicator = indicator.Id
                                    };
                                    _context.EvaluationsPeriodWithCalification.Add(evaluation);
                                    calificationEvaluationLookup[key] = evaluation;
                                }

                                evaluation.Periodo = period;
                                evaluation.Calification = 80 + ((entry.Number + subjectIndex + indicatorIndex + periodIndex) % 21);
                                evaluation.RecuperaPedg = 0;
                                evaluation.Year = year;
                                evaluation.IdSubject = subject.Id;
                                evaluation.GradeStudent = entry.GradeName;
                                evaluation.IdStudent = entry.Student.Id;
                                evaluation.IdAchievementIndicator = indicator.Id;
                            }
                        }
                    }
                }

                if (isPreprimary || isPrimary)
                {
                    var periods = isPreprimary ? PreprimaryPeriods : PrimaryPeriods;
                    foreach (var period in periods)
                    {
                        var commentKey = CommentKey(entry.Student.Id, period, year, entry.GradeName);
                        if (!commentLookup.TryGetValue(commentKey, out var comment))
                        {
                            comment = new ObservationCommentEvaluation
                            {
                                IdStudent = entry.Student.Id
                            };
                            _context.ObservationCommentEvaluation.Add(comment);
                            commentLookup[commentKey] = comment;
                        }

                        comment.Period = period;
                        comment.Comment1 = $"Comentario de ejemplo 1 ({period}): el estudiante demuestra interés, respeto y participación en las actividades.";
                        comment.Comment2 = $"Comentario de ejemplo 2 ({period}): continúa fortaleciendo sus hábitos de estudio y su autonomía.";
                        comment.Year = year;
                        comment.GradeStudent = entry.GradeName;
                        comment.IdStudent = entry.Student.Id;
                    }
                }
            }

            await _context.SaveChangesAsync();
        }

        private async Task MarkInitDataReadyAsync()
        {
            var initData = await _context.Set<InitData>().ToListAsync();
            var requiredDescriptions = new[] { "EducationalCenter", "Teachers", "StudentsAndFather", "Room" };

            foreach (var description in requiredDescriptions)
            {
                if (initData.Any(x => string.Equals(x.Description, description, StringComparison.OrdinalIgnoreCase)))
                {
                    continue;
                }

                var item = new InitData
                {
                    Description = description,
                    Ready = true
                };
                _context.Set<InitData>().Add(item);
                initData.Add(item);
            }

            foreach (var item in initData)
            {
                item.Ready = true;
            }

            await _context.SaveChangesAsync();
        }

        private static int GetDemoAge(string gradeName)
        {
            return gradeName switch
            {
                "Infante" => 1,
                "Párvulo I" => 1,
                "Párvulo II" => 2,
                "Párvulo III" => 3,
                "Pre-Kinder" => 4,
                "Kinder" => 5,
                "Preprimaria" => 6,
                "Primero" => 7,
                "Segundo" => 8,
                "Tercero" => 9,
                "Cuarto" => 10,
                "Quinto" => 11,
                "Sexto" => 12,
                "Primero Secundaria" => 13,
                "Segundo Secundaria" => 14,
                "Tercero Secundaria" => 15,
                "Cuarto Secundaria" => 16,
                "Quinto Secundaria" => 17,
                "Sexto Secundaria" => 18,
                _ => 8
            };
        }

        private static string PeriodEvaluationKey(EvaluationsPeriod item)
        {
            return $"{item.IdStudent}|{item.Periodo}|{item.Year}|{item.IdAchievementIndicator ?? 0}";
        }

        private static string PeriodEvaluationKey(int studentId, string period, int year, int indicatorId)
        {
            return $"{studentId}|{period}|{year}|{indicatorId}";
        }

        private static string CalificationEvaluationKey(EvaluationsPeriodWithCalification item)
        {
            return $"{item.IdStudent}|{item.Periodo}|{item.Year}|{item.IdSubject}|{item.IdAchievementIndicator ?? 0}";
        }

        private static string CalificationEvaluationKey(int studentId, string period, int year, int subjectId, int indicatorId)
        {
            return $"{studentId}|{period}|{year}|{subjectId}|{indicatorId}";
        }

        private static string CommentKey(ObservationCommentEvaluation item)
        {
            return $"{item.IdStudent}|{item.Period}|{item.Year}|{item.GradeStudent}";
        }

        private static string CommentKey(int studentId, string period, int year, string grade)
        {
            return $"{studentId}|{period}|{year}|{grade}";
        }

        private sealed class DemoRoomDefinition
        {
            public string Name { get; init; } = string.Empty;
            public string TypeName { get; init; } = string.Empty;
            public string[] GradeNames { get; init; } = Array.Empty<string>();
            public int TeacherIndex { get; init; }
            public string Location { get; init; } = string.Empty;
            public int Capacity { get; init; }
        }

        private sealed class DemoGradeDefinition
        {
            public string GradeName { get; init; } = string.Empty;
            public Grade Grade { get; init; } = null!;
        }

        private sealed class DemoStudentEntry
        {
            public Student Student { get; init; } = null!;
            public Grade Grade { get; init; } = null!;
            public string GradeName { get; init; } = string.Empty;
            public Room Room { get; init; } = null!;
            public int Number { get; init; }
        }
    }
}
