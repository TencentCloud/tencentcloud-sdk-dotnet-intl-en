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

namespace TencentCloud.Cwp.V20180228.Models
{
    using System.Collections.Generic;

    public class NetAttackEventInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Processing Status: 0 Pending, 1 Processed, 2 Allowlisted, 3 Ignored, 4 Deleted, 5: Defense Enabled.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public ulong? Status{ get; set; }

        /// <summary>
        /// Attack source IP address
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SrcIP")]
        public string SrcIP{ get; set; }

        /// <summary>
        /// Attack Source
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Location")]
        public string Location{ get; set; }

        /// <summary>
        /// Vulnerability name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VulName")]
        public string VulName{ get; set; }

        /// <summary>
        /// Vulnerability ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VulId")]
        public ulong? VulId{ get; set; }

        /// <summary>
        /// Vulnerability CVE ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CVEId")]
        public string CVEId{ get; set; }

        /// <summary>
        /// Vulnerability attack level
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AttackLevel")]
        public ulong? AttackLevel{ get; set; }

        /// <summary>
        /// Vulnerability Defense Status: 0 Disabled, 1 Enabled.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VulDefenceStatus")]
        public ulong? VulDefenceStatus{ get; set; }

        /// <summary>
        /// Whether vulnerabilities support defense. 0: No 1: Yes
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VulSupportDefense")]
        public ulong? VulSupportDefense{ get; set; }

        /// <summary>
        /// Service Process Base64 
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SvcPs")]
        public string SvcPs{ get; set; }

        /// <summary>
        /// Attack packet
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NetPayload")]
        public string NetPayload{ get; set; }

        /// <summary>
        /// Abnormal behavior
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AbnormalAction")]
        public string AbnormalAction{ get; set; }

        /// <summary>
        /// Host UUID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Uuid")]
        public string Uuid{ get; set; }

        /// <summary>
        /// Event ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public ulong? Id{ get; set; }

        /// <summary>
        /// Host Additional Information
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MachineExtraInfo")]
        public MachineExtraInfo MachineExtraInfo{ get; set; }

        /// <summary>
        /// Target port
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DstPort")]
        public ulong? DstPort{ get; set; }

        /// <summary>
        /// Attack count
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Count")]
        public ulong? Count{ get; set; }

        /// <summary>
        /// Machine payment version, 0 Basic version, 1 Pro edition, 2 Flagship edition, 3 Lightweight edition
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PayVersion")]
        public ulong? PayVersion{ get; set; }

        /// <summary>
        /// cvm uuid
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Quuid")]
        public string Quuid{ get; set; }

        /// <summary>
        /// Time of Attack
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MergeTime")]
        public string MergeTime{ get; set; }

        /// <summary>
        /// 0: Attack Attempt 1: Successful Attack
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public ulong? Type{ get; set; }

        /// <summary>
        /// 0: No Compromised Behavior 1: RCE (command execution) 2: Dnslog 3: Writefile
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HostOpType")]
        public ulong? HostOpType{ get; set; }

        /// <summary>
        /// Process Tree, needs to be decoded with base64.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HostOpProcessTree")]
        public string HostOpProcessTree{ get; set; }

        /// <summary>
        /// IP analysis
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IPAnalyse")]
        public IPAnalyse IPAnalyse{ get; set; }

        /// <summary>
        /// Response packet base64 encoded
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NetResponsePayload")]
        public string NetResponsePayload{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "SrcIP", this.SrcIP);
            this.SetParamSimple(map, prefix + "Location", this.Location);
            this.SetParamSimple(map, prefix + "VulName", this.VulName);
            this.SetParamSimple(map, prefix + "VulId", this.VulId);
            this.SetParamSimple(map, prefix + "CVEId", this.CVEId);
            this.SetParamSimple(map, prefix + "AttackLevel", this.AttackLevel);
            this.SetParamSimple(map, prefix + "VulDefenceStatus", this.VulDefenceStatus);
            this.SetParamSimple(map, prefix + "VulSupportDefense", this.VulSupportDefense);
            this.SetParamSimple(map, prefix + "SvcPs", this.SvcPs);
            this.SetParamSimple(map, prefix + "NetPayload", this.NetPayload);
            this.SetParamSimple(map, prefix + "AbnormalAction", this.AbnormalAction);
            this.SetParamSimple(map, prefix + "Uuid", this.Uuid);
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamObj(map, prefix + "MachineExtraInfo.", this.MachineExtraInfo);
            this.SetParamSimple(map, prefix + "DstPort", this.DstPort);
            this.SetParamSimple(map, prefix + "Count", this.Count);
            this.SetParamSimple(map, prefix + "PayVersion", this.PayVersion);
            this.SetParamSimple(map, prefix + "Quuid", this.Quuid);
            this.SetParamSimple(map, prefix + "MergeTime", this.MergeTime);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "HostOpType", this.HostOpType);
            this.SetParamSimple(map, prefix + "HostOpProcessTree", this.HostOpProcessTree);
            this.SetParamObj(map, prefix + "IPAnalyse.", this.IPAnalyse);
            this.SetParamSimple(map, prefix + "NetResponsePayload", this.NetResponsePayload);
        }
    }
}

