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

namespace TencentCloud.Ses.V20201002.Models
{
    using System.Collections.Generic;

    public class ListReceiverDetailsRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Recipient list ID. specifies the value returned during API creation of a recipient list via the CreateReceiver api.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReceiverId")]
        public ulong? ReceiverId{ get; set; }

        /// <summary>
        /// Offset, int, starts from 0.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public ulong? Offset{ get; set; }

        /// <summary>
        /// Number limit, int, no more than 100.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public ulong? Limit{ get; set; }

        /// <summary>
        /// Recipient address. length: 0-50. example: xxx@te.com. fuzzy query is supported.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Email")]
        public string Email{ get; set; }

        /// <summary>
        /// Find start time.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTimeBegin")]
        public string CreateTimeBegin{ get; set; }

        /// <summary>
        /// Search end time.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTimeEnd")]
        public string CreateTimeEnd{ get; set; }

        /// <summary>
        /// 1: valid; 2: invalid.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public ulong? Status{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ReceiverId", this.ReceiverId);
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamSimple(map, prefix + "Email", this.Email);
            this.SetParamSimple(map, prefix + "CreateTimeBegin", this.CreateTimeBegin);
            this.SetParamSimple(map, prefix + "CreateTimeEnd", this.CreateTimeEnd);
            this.SetParamSimple(map, prefix + "Status", this.Status);
        }
    }
}

