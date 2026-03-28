import actions from 'actions';
import core from 'core';
import { isMobile } from 'helpers/device';
import PropTypes from 'prop-types';
import React from 'react';
import { connect } from 'react-redux';
import './Outline.scss';

class Outline extends React.PureComponent {
  static propTypes = {
    outline: PropTypes.object.isRequired,
    closeElement: PropTypes.func.isRequired,
    isVisible: PropTypes.bool.isRequired,
  }

  state = {
    isExpanded: false,
  }

  onClickExpand = () => {
    this.setState(prevState => ({
      isExpanded: !prevState.isExpanded,
    }));
  }

  onClickOutline = () => {
    const { outline, closeElement } = this.props;
    selectedHighlight(outline);
    core.goToOutline(outline);
    const outlineContainer = document.getElementById(outline.name);
    const outlineContainers = document.querySelectorAll("button.custom-title");
    outlineContainers.forEach(el => {
       el.classList.remove('ui-state-active'); 
    });
    outlineContainer.classList.add('ui-state-active');
    if(!this.state.isExpanded){
      this.setState(prevState => ({
        isExpanded: !prevState.isExpanded,
      }));
    }
    if (isMobile()) {
      closeElement('leftPanel');
    }
  }

  render() {
    const { outline, isVisible, closeElement } = this.props;
    const { isExpanded } = this.state;

    return (
      <div className={`Outline custom-outline ${ (outline.children.length > 0) ? 'fireclickevent': '' } ${isVisible ? 'visible' : 'hidden'}`}>
        <div className="padding custom-padding">
          {(outline.children.length > 0) &&
            <div className={`arrow ${isExpanded ? 'expanded custom-expand' : 'collapsed custom-collaps'}`} onClick={this.onClickExpand}>
              {/* <Icon glyph="ic_chevron_down_black_24px" /> */}
            </div>
          }
        </div>
        <div className="content custom-content">
          <button className="title custom-title" id={outline.name} 
          onClick={this.onClickOutline}>
            {outline.name}
          </button>
          {outline.children.map((outline, i) => (
            <Outline outline={outline} key={i} isVisible={isExpanded} closeElement={closeElement} />
          ))}
        </div>
      </div>
    );
  }
}

const mapDispatchToProps = {
  closeElement: actions.closeElement,
};

export default connect(null, mapDispatchToProps)(Outline);