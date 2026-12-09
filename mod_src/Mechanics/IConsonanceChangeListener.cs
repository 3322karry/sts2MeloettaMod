using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace MeloettaMod.Mechanics;

/// <summary>监听音谐变化（正负都会收到）。用于湿润之声、庞克摇滚等。</summary>
public interface IConsonanceChangeListener
{
    Task OnConsonanceChanged(PlayerChoiceContext choiceContext, Creature owner, int delta, CardModel? source);
}
