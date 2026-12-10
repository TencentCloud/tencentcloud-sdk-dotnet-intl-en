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

    public class AlertInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Alarm ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ID")]
        public string ID{ get; set; }

        /// <summary>
        /// Alarm name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// Alarm source
        /// CFW: Cloud firewall
        /// WAF: Web application firewall
        /// CWP: Host Security
        /// CSIP: Cloud Security Center
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Source")]
        public string Source{ get; set; }

        /// <summary>
        /// Alarm level
        /// 1: Prompt
        /// 2: Low-risk
        /// 3: Medium risk
        /// 4: High risk
        /// 5: Critical
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Level")]
        public ulong? Level{ get; set; }

        /// <summary>
        /// Attacker
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Attacker")]
        public RoleInfo Attacker{ get; set; }

        /// <summary>
        /// Victim.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Victim")]
        public RoleInfo Victim{ get; set; }

        /// <summary>
        /// Evidence data (for example, attack content, base64 encoded)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EvidenceData")]
        public string EvidenceData{ get; set; }

        /// <summary>
        /// Evidence location (such as protocol port)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EvidenceLocation")]
        public string EvidenceLocation{ get; set; }

        /// <summary>
        /// Evidence Path
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EvidencePath")]
        public string EvidencePath{ get; set; }

        /// <summary>
        /// First alarm time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// Latest Alarm Time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public string UpdateTime{ get; set; }

        /// <summary>
        /// Alarm count
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Count")]
        public ulong? Count{ get; set; }

        /// <summary>
        /// Emergency Mitigation Suggestions
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UrgentSuggestion")]
        public string UrgentSuggestion{ get; set; }

        /// <summary>
        /// Radical Treatment Suggestion
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RemediationSuggestion")]
        public string RemediationSuggestion{ get; set; }

        /// <summary>
        /// Processing status
        /// 0: Unprocessed; 1: Ignored; 2: Processed.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public ulong? Status{ get; set; }

        /// <summary>
        /// Alarm Handling Type
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProcessType")]
        public string ProcessType{ get; set; }

        /// <summary>
        /// Major Category of Alarm
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// Alarm Subcategory
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubType")]
        public string SubType{ get; set; }

        /// <summary>
        /// Dropdown Field
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExtraInfo")]
        public AlertExtraInfo ExtraInfo{ get; set; }

        /// <summary>
        /// Aggregate Fields
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Key")]
        public string Key{ get; set; }

        /// <summary>
        /// Alarm Date
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Date")]
        public string Date{ get; set; }

        /// <summary>
        /// appid
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppID")]
        public string AppID{ get; set; }

        /// <summary>
        /// Account name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NickName")]
        public string NickName{ get; set; }

        /// <summary>
        /// Account ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Uin")]
        public string Uin{ get; set; }

        /// <summary>
        /// Action
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Action")]
        public ulong? Action{ get; set; }

        /// <summary>
        /// Risk detection
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RiskInvestigation")]
        public string RiskInvestigation{ get; set; }

        /// <summary>
        /// Risk handling
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RiskTreatment")]
        public string RiskTreatment{ get; set; }

        /// <summary>
        /// Log type
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogType")]
        public string LogType{ get; set; }

        /// <summary>
        /// Statement retrieval
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogSearch")]
        public string LogSearch{ get; set; }

        /// <summary>
        /// Alarm name in English (temporarily supported for the English version of the China site).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NameEn")]
        public string NameEn{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ID", this.ID);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Source", this.Source);
            this.SetParamSimple(map, prefix + "Level", this.Level);
            this.SetParamObj(map, prefix + "Attacker.", this.Attacker);
            this.SetParamObj(map, prefix + "Victim.", this.Victim);
            this.SetParamSimple(map, prefix + "EvidenceData", this.EvidenceData);
            this.SetParamSimple(map, prefix + "EvidenceLocation", this.EvidenceLocation);
            this.SetParamSimple(map, prefix + "EvidencePath", this.EvidencePath);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
            this.SetParamSimple(map, prefix + "Count", this.Count);
            this.SetParamSimple(map, prefix + "UrgentSuggestion", this.UrgentSuggestion);
            this.SetParamSimple(map, prefix + "RemediationSuggestion", this.RemediationSuggestion);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "ProcessType", this.ProcessType);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "SubType", this.SubType);
            this.SetParamObj(map, prefix + "ExtraInfo.", this.ExtraInfo);
            this.SetParamSimple(map, prefix + "Key", this.Key);
            this.SetParamSimple(map, prefix + "Date", this.Date);
            this.SetParamSimple(map, prefix + "AppID", this.AppID);
            this.SetParamSimple(map, prefix + "NickName", this.NickName);
            this.SetParamSimple(map, prefix + "Uin", this.Uin);
            this.SetParamSimple(map, prefix + "Action", this.Action);
            this.SetParamSimple(map, prefix + "RiskInvestigation", this.RiskInvestigation);
            this.SetParamSimple(map, prefix + "RiskTreatment", this.RiskTreatment);
            this.SetParamSimple(map, prefix + "LogType", this.LogType);
            this.SetParamSimple(map, prefix + "LogSearch", this.LogSearch);
            this.SetParamSimple(map, prefix + "NameEn", this.NameEn);
        }
    }
}

