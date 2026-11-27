namespace CleanBlazor.Shared.Routes;

/// <summary>Route constants shared by controllers and Refit clients.</summary>
public static class ApiRoutes
{
    /// <summary>Routes for the Todos API.</summary>
    public static class Todos
    {
        /// <summary>Base route.</summary>
        public const string Base = "/api/Todos";

        /// <summary>Route for listing all items.</summary>
        public const string GetAll = $"{Base}/GetAll";

        /// <summary>Route for toggling an item's completion.</summary>
        public const string Toggle = $"{Base}/Toggle/{{id}}";

        /// <summary>Route for creating an item.</summary>
        public const string Create = $"{Base}/Create";
    }

    /// <summary>Routes for the Categories API.</summary>
    public static class Categories
    {
        /// <summary>Base route.</summary>
        public const string Base = "/api/Categories";

        /// <summary>Route for listing all categories.</summary>
        public const string GetAll = $"{Base}/GetAll";
    }

    /// <summary>Routes for the mock sign-in API.</summary>
    public static class Auth
    {
        /// <summary>Base route.</summary>
        public const string Base = "/api/Auth";

        /// <summary>Route for listing the mock users.</summary>
        public const string Users = $"{Base}/Users";

        /// <summary>Route for signing in.</summary>
        public const string Login = $"{Base}/Login";

        /// <summary>Route for signing out.</summary>
        public const string Logout = $"{Base}/Logout";
    }

    /// <summary>Routes for browser-to-server logging.</summary>
    public static class ClientLogs
    {
        /// <summary>Base route.</summary>
        public const string Base = "/api/ClientLogs";

        /// <summary>Route for writing a browser log entry.</summary>
        public const string Write = $"{Base}/Write";
    }
}

