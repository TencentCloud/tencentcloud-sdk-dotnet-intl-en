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

namespace TencentCloud.Tcss.V20201101.Models
{
    using System.Collections.Generic;

    public class K8sApiAbnormalTendencyItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Date</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Date")]
        public string Date{ get; set; }

        /// <summary>
        /// <p>Number of abnormal UA request events.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExceptionUARequestCount")]
        public ulong? ExceptionUARequestCount{ get; set; }

        /// <summary>
        /// <p>Number of anonymous user permission events.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AnonymousUserRightCount")]
        public ulong? AnonymousUserRightCount{ get; set; }

        /// <summary>
        /// <p>Number of credential information acquisition events.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CredentialInformationObtainCount")]
        public ulong? CredentialInformationObtainCount{ get; set; }

        /// <summary>
        /// <p>Number of sensitive data mount events.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SensitiveDataMountCount")]
        public ulong? SensitiveDataMountCount{ get; set; }

        /// <summary>
        /// <p>Number of command execution events.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CmdExecCount")]
        public ulong? CmdExecCount{ get; set; }

        /// <summary>
        /// <p>Number of abnormal scheduled task events.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AbnormalScheduledTaskCount")]
        public ulong? AbnormalScheduledTaskCount{ get; set; }

        /// <summary>
        /// <p>Number of static Pod creations.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StaticsPodCreateCount")]
        public ulong? StaticsPodCreateCount{ get; set; }

        /// <summary>
        /// <p>Number of suspicious container creations.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DoubtfulContainerCreateCount")]
        public ulong? DoubtfulContainerCreateCount{ get; set; }

        /// <summary>
        /// <p>Number of custom rule events.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserDefinedRuleCount")]
        public ulong? UserDefinedRuleCount{ get; set; }

        /// <summary>
        /// <p>Number of anonymous access events.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AnonymousAccessCount")]
        public ulong? AnonymousAccessCount{ get; set; }

        /// <summary>
        /// <p>Number of privileged container events.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PrivilegeContainerCount")]
        public ulong? PrivilegeContainerCount{ get; set; }

        /// <summary>
        /// <p>Number of alarms corresponding to the rule type.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleTypeCountSet")]
        public K8SAPIRuleTypeCountItem[] RuleTypeCountSet{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Date", this.Date);
            this.SetParamSimple(map, prefix + "ExceptionUARequestCount", this.ExceptionUARequestCount);
            this.SetParamSimple(map, prefix + "AnonymousUserRightCount", this.AnonymousUserRightCount);
            this.SetParamSimple(map, prefix + "CredentialInformationObtainCount", this.CredentialInformationObtainCount);
            this.SetParamSimple(map, prefix + "SensitiveDataMountCount", this.SensitiveDataMountCount);
            this.SetParamSimple(map, prefix + "CmdExecCount", this.CmdExecCount);
            this.SetParamSimple(map, prefix + "AbnormalScheduledTaskCount", this.AbnormalScheduledTaskCount);
            this.SetParamSimple(map, prefix + "StaticsPodCreateCount", this.StaticsPodCreateCount);
            this.SetParamSimple(map, prefix + "DoubtfulContainerCreateCount", this.DoubtfulContainerCreateCount);
            this.SetParamSimple(map, prefix + "UserDefinedRuleCount", this.UserDefinedRuleCount);
            this.SetParamSimple(map, prefix + "AnonymousAccessCount", this.AnonymousAccessCount);
            this.SetParamSimple(map, prefix + "PrivilegeContainerCount", this.PrivilegeContainerCount);
            this.SetParamArrayObj(map, prefix + "RuleTypeCountSet.", this.RuleTypeCountSet);
        }
    }
}

