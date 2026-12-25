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

    public class DescribeBruteAttackConfigEDRResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Currently effective gear selection of the custom rule (judgment rules), 1-5 rules; when IsDefault=true, it is the subset shown for the default rule set (3 rules by default)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Rules")]
        public BruteAttackConfigRuleEDR[] Rules{ get; set; }

        /// <summary>
        /// <p>Custom rule blocking switch: 0-off 1-on</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BanByRule")]
        public ulong? BanByRule{ get; set; }

        /// <summary>
        /// <p>Built-in block IP blocking switch: 0-off 1-on</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BanBlackIp")]
        public ulong? BanBlackIp{ get; set; }

        /// <summary>
        /// <p>Built-in vulnerability IP blocking switch: 0 - off, 1 - on</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BanVulIp")]
        public ulong? BanVulIp{ get; set; }

        /// <summary>
        /// <p>Blocking duration, in seconds; default value is 3600 when IsDefault=true</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BanTtl")]
        public ulong? BanTtl{ get; set; }

        /// <summary>
        /// <p>Asset scope where the custom rule takes effect: 0 - specified hosts (hit by CustomQuuids or CustomTagIds) 1 - all hosts</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomScope")]
        public ulong? CustomScope{ get; set; }

        /// <summary>
        /// <p>Custom rule - selected host QUUID list (valid when CustomScope=0)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomQuuids")]
        public string[] CustomQuuids{ get; set; }

        /// <summary>
        /// <p>Custom rule - remove Host QUUID list, highest priority, effective for all CustomScope</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomExcludeQuuids")]
        public string[] CustomExcludeQuuids{ get; set; }

        /// <summary>
        /// <p>Custom rule - Security center tag ID list (when CustomScope=0, it is in OR relationship with CustomQuuids)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomTagIds")]
        public string[] CustomTagIds{ get; set; }

        /// <summary>
        /// <p>Asset scope where the built-in rule takes effect: 0 - specified hosts (hit by SystemQuuids or SystemTagIds) 1 - all hosts</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SystemScope")]
        public ulong? SystemScope{ get; set; }

        /// <summary>
        /// <p>Built-in rule - selected host QUUID list (valid when SystemScope=0)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SystemQuuids")]
        public string[] SystemQuuids{ get; set; }

        /// <summary>
        /// <p>Built-in rule - remove Host QUUID list, highest priority, effective for all SystemScope</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SystemExcludeQuuids")]
        public string[] SystemExcludeQuuids{ get; set; }

        /// <summary>
        /// <p>Built-in rule - Security center tag ID list (when SystemScope=0, it is in OR relationship with SystemQuuids)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SystemTagIds")]
        public string[] SystemTagIds{ get; set; }

        /// <summary>
        /// <p>true indicates the tenant has never saved judgment rules, and Rules and BanTtl are default values (not stored). false indicates the saved configuration in the database</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsDefault")]
        public bool? IsDefault{ get; set; }

        /// <summary>
        /// <p>Last modification time (YYYY-MM-DD HH:MM:SS). It is an empty string when IsDefault=true.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModifyTime")]
        public string ModifyTime{ get; set; }

        /// <summary>
        /// <p>Whether intelligent allowlisting is enabled</p><p>Enumeration values:</p><ul><li>0: Disabled</li><li>1: Enabled</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OpenSmartMode")]
        public long? OpenSmartMode{ get; set; }

        /// <summary>
        /// The unique request ID, generated by the server, will be returned for every request (if the request fails to reach the server for other reasons, the request will not obtain a RequestId). RequestId is required for locating a problem.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestId")]
        public string RequestId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArrayObj(map, prefix + "Rules.", this.Rules);
            this.SetParamSimple(map, prefix + "BanByRule", this.BanByRule);
            this.SetParamSimple(map, prefix + "BanBlackIp", this.BanBlackIp);
            this.SetParamSimple(map, prefix + "BanVulIp", this.BanVulIp);
            this.SetParamSimple(map, prefix + "BanTtl", this.BanTtl);
            this.SetParamSimple(map, prefix + "CustomScope", this.CustomScope);
            this.SetParamArraySimple(map, prefix + "CustomQuuids.", this.CustomQuuids);
            this.SetParamArraySimple(map, prefix + "CustomExcludeQuuids.", this.CustomExcludeQuuids);
            this.SetParamArraySimple(map, prefix + "CustomTagIds.", this.CustomTagIds);
            this.SetParamSimple(map, prefix + "SystemScope", this.SystemScope);
            this.SetParamArraySimple(map, prefix + "SystemQuuids.", this.SystemQuuids);
            this.SetParamArraySimple(map, prefix + "SystemExcludeQuuids.", this.SystemExcludeQuuids);
            this.SetParamArraySimple(map, prefix + "SystemTagIds.", this.SystemTagIds);
            this.SetParamSimple(map, prefix + "IsDefault", this.IsDefault);
            this.SetParamSimple(map, prefix + "ModifyTime", this.ModifyTime);
            this.SetParamSimple(map, prefix + "OpenSmartMode", this.OpenSmartMode);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

