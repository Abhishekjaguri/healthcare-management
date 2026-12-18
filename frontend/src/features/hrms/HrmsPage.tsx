import prototype from './hrms-prototype.html?raw'

export default function HrmsPage() {
  return <iframe className="hrms-frame" title="Smart Hospital HRMS" srcDoc={prototype} sandbox="allow-scripts allow-downloads allow-modals allow-forms" />
}
