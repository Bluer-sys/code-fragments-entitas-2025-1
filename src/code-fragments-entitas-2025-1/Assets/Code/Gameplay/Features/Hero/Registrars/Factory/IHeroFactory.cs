using UnityEngine;

namespace Code.Gameplay.Features.Hero.Registrars.Factory
{
	public interface IHeroFactory
	{
		GameEntity Create(Vector3 at);
	}
}
