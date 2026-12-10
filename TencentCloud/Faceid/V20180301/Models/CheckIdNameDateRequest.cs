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

namespace TencentCloud.Faceid.V20180301.Models
{
    using System.Collections.Generic;

    public class CheckIdNameDateRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// Identity card number.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IdCard")]
        public string IdCard{ get; set; }

        /// <summary>
        /// ID card validity start time.
        /// -Format: YYYYMMDD, for example: 20210701.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ValidityBegin")]
        public string ValidityBegin{ get; set; }

        /// <summary>
        /// ID card expiration time.
        /// Format: YYYYMMDD, use "00000000" for long-term, for example: 20210701.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ValidityEnd")]
        public string ValidityEnd{ get; set; }

        /// <summary>
        /// Sensitive data encryption info.
        /// -Users with encryption requirements for incoming information (name, identity card number) can use this parameter. For details, please click the left-side link.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Encryption")]
        public Encryption Encryption{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "IdCard", this.IdCard);
            this.SetParamSimple(map, prefix + "ValidityBegin", this.ValidityBegin);
            this.SetParamSimple(map, prefix + "ValidityEnd", this.ValidityEnd);
            this.SetParamObj(map, prefix + "Encryption.", this.Encryption);
        }
    }
}

