using System;
using System.Windows.Forms;

namespace NTSoluções.Utilitys
{
    public sealed class HoverShadowBehavior
    {
        private readonly Control _host;
        private readonly System.Windows.Forms.Timer _timer = new() { Interval = 15 };

        private int _shadowOffset = 4;
        private int _targetShadow = 4;

        public int ShadowOffset => _shadowOffset;
        public bool IsHovered => _targetShadow > 4;

        public event Action? OnInvalidate;

        public HoverShadowBehavior(Control host)
        {
            _host = host;

            _timer.Tick += (_, __) => Animate();

            AttachHover(host);
            AttachToChildren(host);
        }

        private void AttachHover(Control control)
        {
            control.MouseEnter += (_, __) => Start(8);
            control.MouseLeave += (_, __) => Start(4);
        }

        private void AttachToChildren(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                AttachHover(c);
                AttachToChildren(c);
            }

            parent.ControlAdded += (_, e) =>
            {
                AttachHover(e.Control);
                AttachToChildren(e.Control);
            };
        }


        private void Start(int target)
        {
            _targetShadow = target;
            _timer.Start();
        }

        private void Animate()
        {
            if (_shadowOffset < _targetShadow)
                _shadowOffset++;
            else if (_shadowOffset > _targetShadow)
                _shadowOffset--;
            else
                _timer.Stop();

            OnInvalidate?.Invoke();
        }

        public void Dispose()
        {
            _timer.Stop();
            _timer.Dispose();
        }
    }
}
