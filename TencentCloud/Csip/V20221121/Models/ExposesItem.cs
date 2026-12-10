/*
 * Copyright (c) 2018-2025 Tencent. All Rights Reserved.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing,
 * software distributed under the License is distributed on an
 * "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY
 * KIND, either express or implied.  See the License for the
 * specific language governing permissions and limitations
 * under the License.
 */

namespace TencentCloud.Csip.V20221121.Models
{
    using System.Collections.Generic;

    public class ExposesItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Cloud service provider.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Provider")]
        public string Provider{ get; set; }

        /// <summary>
        /// <p>Cloud account name</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CloudAccountName")]
        public string CloudAccountName{ get; set; }

        /// <summary>
        /// <p>Cloud account</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CloudAccountId")]
        public string CloudAccountId{ get; set; }

        /// <summary>
        /// <p>Domain Name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Domain")]
        public string Domain{ get; set; }

        /// <summary>
        /// <p>IP</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Ip")]
        public string Ip{ get; set; }

        /// <summary>
        /// <p>Port or port range</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Port")]
        public string Port{ get; set; }

        /// <summary>
        /// <p>Open.</p><p>Valid values:</p><ul><li>close: Inaccessible</li><li>open: Fully open</li><li>acl: Restricted access</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// <p>Risk type.</p><p>Valid values:</p><ul><li>high_risk_port: High-risk port</li><li>no_standard_port: Non-standard port</li><li>no_waf_protection: No WAF protection</li><li>other: Other</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RiskType")]
        public string RiskType{ get; set; }

        /// <summary>
        /// <p>acl type</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AclType")]
        public string AclType{ get; set; }

        /// <summary>
        /// <p>acl list</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AclList")]
        public string AclList{ get; set; }

        /// <summary>
        /// <p>Asset ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetId")]
        public string AssetId{ get; set; }

        /// <summary>
        /// <p>Instance name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceName")]
        public string InstanceName{ get; set; }

        /// <summary>
        /// <p>Asset type</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetType")]
        public string AssetType{ get; set; }

        /// <summary>
        /// <p>Number of port services</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PortServiceCount")]
        public ulong? PortServiceCount{ get; set; }

        /// <summary>
        /// <p>Number of high-risk ports</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HighRiskPortServiceCount")]
        public ulong? HighRiskPortServiceCount{ get; set; }

        /// <summary>
        /// <p>Number of web applications</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WebAppCount")]
        public ulong? WebAppCount{ get; set; }

        /// <summary>
        /// <p>Number of web applications at risk</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RiskWebAppCount")]
        public ulong? RiskWebAppCount{ get; set; }

        /// <summary>
        /// <p>Number of weak passwords</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WeakPasswordCount")]
        public ulong? WeakPasswordCount{ get; set; }

        /// <summary>
        /// <p>Number of vulnerabilities</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VulCount")]
        public ulong? VulCount{ get; set; }

        /// <summary>
        /// <p>First discovery time</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// <p>Latest update time.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public string UpdateTime{ get; set; }

        /// <summary>
        /// <p>Instance Type Name</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetTypeName")]
        public string AssetTypeName{ get; set; }

        /// <summary>
        /// <p>Open status</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DisplayStatus")]
        public string DisplayStatus{ get; set; }

        /// <summary>
        /// <p>Port status</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DisplayRiskType")]
        public string DisplayRiskType{ get; set; }

        /// <summary>
        /// <p>Scan task status.</p><p>Valid values:</p><ul><li>running: Task running</li><li>finish: Task completed</li><li>fail: Task failed</li><li>stop: Task stopped</li><li>unknown: Unknown</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScanTaskStatus")]
        public string ScanTaskStatus{ get; set; }

        /// <summary>
        /// <p>uuid</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Uuid")]
        public string Uuid{ get; set; }

        /// <summary>
        /// <p>Whether a security check has been performed</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HasScan")]
        public string HasScan{ get; set; }

        /// <summary>
        /// <p>Tenant ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppId")]
        public ulong? AppId{ get; set; }

        /// <summary>
        /// <p>Tenant ID string</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppIdStr")]
        public string AppIdStr{ get; set; }

        /// <summary>
        /// <p>Record ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExposureID")]
        public ulong? ExposureID{ get; set; }

        /// <summary>
        /// <p>Number of open ports</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PortDetectCount")]
        public ulong? PortDetectCount{ get; set; }

        /// <summary>
        /// <p>Port exposure result</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PortDetectResult")]
        public string PortDetectResult{ get; set; }

        /// <summary>
        /// <p>Tag.</p><p>Valid values:</p><ul><li>legit_business: Legitimate business</li><li>to_governance: Governance required</li><li>temporary_open: Temporarily open</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tag")]
        public string Tag{ get; set; }

        /// <summary>
        /// <p>Remarks.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Comment")]
        public string Comment{ get; set; }

        /// <summary>
        /// <p>Number of risks pending governance</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ToGovernedRiskCount")]
        public ulong? ToGovernedRiskCount{ get; set; }

        /// <summary>
        /// <p>Risk content pending governance</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ToGovernedRiskContent")]
        public string ToGovernedRiskContent{ get; set; }

        /// <summary>
        /// <p>Asset type icon</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetTypeIconURL")]
        public string AssetTypeIconURL{ get; set; }

        /// <summary>
        /// <p>3D icon of asset type</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetTypeIconSolidURL")]
        public string AssetTypeIconSolidURL{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Provider", this.Provider);
            this.SetParamSimple(map, prefix + "CloudAccountName", this.CloudAccountName);
            this.SetParamSimple(map, prefix + "CloudAccountId", this.CloudAccountId);
            this.SetParamSimple(map, prefix + "Domain", this.Domain);
            this.SetParamSimple(map, prefix + "Ip", this.Ip);
            this.SetParamSimple(map, prefix + "Port", this.Port);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "RiskType", this.RiskType);
            this.SetParamSimple(map, prefix + "AclType", this.AclType);
            this.SetParamSimple(map, prefix + "AclList", this.AclList);
            this.SetParamSimple(map, prefix + "AssetId", this.AssetId);
            this.SetParamSimple(map, prefix + "InstanceName", this.InstanceName);
            this.SetParamSimple(map, prefix + "AssetType", this.AssetType);
            this.SetParamSimple(map, prefix + "PortServiceCount", this.PortServiceCount);
            this.SetParamSimple(map, prefix + "HighRiskPortServiceCount", this.HighRiskPortServiceCount);
            this.SetParamSimple(map, prefix + "WebAppCount", this.WebAppCount);
            this.SetParamSimple(map, prefix + "RiskWebAppCount", this.RiskWebAppCount);
            this.SetParamSimple(map, prefix + "WeakPasswordCount", this.WeakPasswordCount);
            this.SetParamSimple(map, prefix + "VulCount", this.VulCount);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
            this.SetParamSimple(map, prefix + "AssetTypeName", this.AssetTypeName);
            this.SetParamSimple(map, prefix + "DisplayStatus", this.DisplayStatus);
            this.SetParamSimple(map, prefix + "DisplayRiskType", this.DisplayRiskType);
            this.SetParamSimple(map, prefix + "ScanTaskStatus", this.ScanTaskStatus);
            this.SetParamSimple(map, prefix + "Uuid", this.Uuid);
            this.SetParamSimple(map, prefix + "HasScan", this.HasScan);
            this.SetParamSimple(map, prefix + "AppId", this.AppId);
            this.SetParamSimple(map, prefix + "AppIdStr", this.AppIdStr);
            this.SetParamSimple(map, prefix + "ExposureID", this.ExposureID);
            this.SetParamSimple(map, prefix + "PortDetectCount", this.PortDetectCount);
            this.SetParamSimple(map, prefix + "PortDetectResult", this.PortDetectResult);
            this.SetParamSimple(map, prefix + "Tag", this.Tag);
            this.SetParamSimple(map, prefix + "Comment", this.Comment);
            this.SetParamSimple(map, prefix + "ToGovernedRiskCount", this.ToGovernedRiskCount);
            this.SetParamSimple(map, prefix + "ToGovernedRiskContent", this.ToGovernedRiskContent);
            this.SetParamSimple(map, prefix + "AssetTypeIconURL", this.AssetTypeIconURL);
            this.SetParamSimple(map, prefix + "AssetTypeIconSolidURL", this.AssetTypeIconSolidURL);
        }
    }
}

