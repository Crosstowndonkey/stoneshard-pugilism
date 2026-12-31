function scr_pugilism_bare()
{
    // A trained fighter with nothing in either hand. Sudden Lunge and Seize the Initiative ask for "any weapon"; then the fists count as one.
    return scr_pugilism_hands() == 2 && scr_pugilism_known() > 0;
}
