namespace DI.Services;

class PostService(IUserService userService)
{
    private readonly IUserService _userSerive = userService;
}
