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

    public class ModifyBruteAttackConfigEDRRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Custom rule (determining rule) gear selection, 1-5 rules; each TimeRange takes values 1, 5, 10, 15, 20, 30, 60 and cannot be duplicated, LoginFailTimes is more than 0; full coverage by 5 gears, unused gears are set to 0</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Rules")]
        public BruteAttackConfigRuleEDRInput[] Rules{ get; set; }

        /// <summary>
        /// <p>Custom rule blocking switch: 0-off, 1-on</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BanByRule")]
        public ulong? BanByRule{ get; set; }

        /// <summary>
        /// <p>Built-in block IP blocking switch: 0-off 1-on</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BanBlackIp")]
        public ulong? BanBlackIp{ get; set; }

        /// <summary>
        /// <p>Built-in vulnerability IP blocking switch: 0-off 1-on</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BanVulIp")]
        public ulong? BanVulIp{ get; set; }

        /// <summary>
        /// <p>Default block duration, in seconds, minimum 300</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BanTtl")]
        public ulong? BanTtl{ get; set; }

        /// <summary>
        /// <p>Asset scope where the custom rule takes effect: 0 - specified hosts; 1 - all hosts. When it is 0, CustomQuuids and CustomTagIds cannot be empty at the same time.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomScope")]
        public ulong? CustomScope{ get; set; }

        /// <summary>
        /// <p>Built-in rule effective asset scope: 0-specified hosts 1-all hosts; when set to 0, SystemQuuids and SystemTagIds cannot be empty at the same time</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SystemScope")]
        public ulong? SystemScope{ get; set; }

        /// <summary>
        /// <p>Whether to enable intelligent allowlisting</p><p>Enumeration values:</p><ul><li>0: Off</li><li>1: On</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OpenSmartMode")]
        public long? OpenSmartMode{ get; set; }

        /// <summary>
        /// <p>Group account member id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemberId")]
        public string[] MemberId{ get; set; }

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
        /// <p>Built-in rule - selected host QUUID list (valid when SystemScope=0)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SystemQuuids")]
        public string[] SystemQuuids{ get; set; }

        /// <summary>
        /// <p>Built-in rule - remove Host QUUID list, highest priority, takes effect for ALL SystemScope</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SystemExcludeQuuids")]
        public string[] SystemExcludeQuuids{ get; set; }

        /// <summary>
        /// <p>Built-in rule - Security center tag ID list (when SystemScope=0, it is OR with SystemQuuids)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SystemTagIds")]
        public string[] SystemTagIds{ get; set; }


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
            this.SetParamSimple(map, prefix + "SystemScope", this.SystemScope);
            this.SetParamSimple(map, prefix + "OpenSmartMode", this.OpenSmartMode);
            this.SetParamArraySimple(map, prefix + "MemberId.", this.MemberId);
            this.SetParamArraySimple(map, prefix + "CustomQuuids.", this.CustomQuuids);
            this.SetParamArraySimple(map, prefix + "CustomExcludeQuuids.", this.CustomExcludeQuuids);
            this.SetParamArraySimple(map, prefix + "CustomTagIds.", this.CustomTagIds);
            this.SetParamArraySimple(map, prefix + "SystemQuuids.", this.SystemQuuids);
            this.SetParamArraySimple(map, prefix + "SystemExcludeQuuids.", this.SystemExcludeQuuids);
            this.SetParamArraySimple(map, prefix + "SystemTagIds.", this.SystemTagIds);
        }
    }
}

