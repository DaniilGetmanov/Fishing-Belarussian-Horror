using System.Collections;
using System.Collections.Generic;
using Game.Scripts.Gameplay;
using Game.Scripts.Gameplay.Views;
using UnityEngine;
using Zenject;

public class GameplayInstaller : MonoInstaller<GameplayInstaller>
{
    [SerializeField] private Transform _spawnPoint;
    [SerializeField] private CharacterView _characterprefab;

    public override void InstallBindings() //
    {
        BindCharacterView(); //
        BindCharacterMover(); //
    }

    private void BindCharacterMover()
    {
        Container
            .Bind<CharacterView>()
            .FromComponentInNewPrefab(_characterprefab)
            .UnderTransform(_spawnPoint)
            .AsSingle()
            .NonLazy();
    }

    private void BindCharacterView()
    {
        Container.BindInterfacesAndSelfTo<CharacterMover>().AsSingle().NonLazy();
    }
}