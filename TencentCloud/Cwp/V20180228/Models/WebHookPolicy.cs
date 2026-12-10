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

    public class WebHookPolicy : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public long? Id{ get; set; }

        /// <summary>
        /// Policy name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// Event type
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Events")]
        public WebHookEventKv[] Events{ get; set; }

        /// <summary>
        /// Host scope
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HostLabels")]
        public WebHookHostLabel[] HostLabels{ get; set; }

        /// <summary>
        /// Recipient
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Receivers")]
        public WebHookReceiver[] Receivers{ get; set; }

        /// <summary>
        /// Format. 0: text; 1: JSON.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Format")]
        public long? Format{ get; set; }

        /// <summary>
        /// Custom passthrough field
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomFields")]
        public WebHookCustomField[] CustomFields{ get; set; }

        /// <summary>
        /// Whether it is disabled [1: disabled|0: enabled]
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsDisabled")]
        public long? IsDisabled{ get; set; }

        /// <summary>
        /// List of hosts
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Quuids")]
        public string[] Quuids{ get; set; }

        /// <summary>
        /// Number of hosts
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HostCount")]
        public long? HostCount{ get; set; }

        /// <summary>
        /// List of machines to be excluded.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExcludedQuuids")]
        public string[] ExcludedQuuids{ get; set; }

        /// <summary>
        /// Push language type, Chinese zh, English en	
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MsgLanguage")]
        public string MsgLanguage{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamArrayObj(map, prefix + "Events.", this.Events);
            this.SetParamArrayObj(map, prefix + "HostLabels.", this.HostLabels);
            this.SetParamArrayObj(map, prefix + "Receivers.", this.Receivers);
            this.SetParamSimple(map, prefix + "Format", this.Format);
            this.SetParamArrayObj(map, prefix + "CustomFields.", this.CustomFields);
            this.SetParamSimple(map, prefix + "IsDisabled", this.IsDisabled);
            this.SetParamArraySimple(map, prefix + "Quuids.", this.Quuids);
            this.SetParamSimple(map, prefix + "HostCount", this.HostCount);
            this.SetParamArraySimple(map, prefix + "ExcludedQuuids.", this.ExcludedQuuids);
            this.SetParamSimple(map, prefix + "MsgLanguage", this.MsgLanguage);
        }
    }
}

