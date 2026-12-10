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

namespace TencentCloud.Domain.V20180808.Models
{
    using System.Collections.Generic;

    public class CreateIntlTemplateRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// The registrant contact.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegistrantContact")]
        public RegistrantContact RegistrantContact{ get; set; }

        /// <summary>
        /// The admin contact.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AdminContact")]
        public AdminContact AdminContact{ get; set; }

        /// <summary>
        /// The technical contact.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TechnicalContact")]
        public TechnicalContact TechnicalContact{ get; set; }

        /// <summary>
        /// The contact person for bills.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BillingContact")]
        public BillingContact BillingContact{ get; set; }

        /// <summary>
        /// The profile type. Valid values: `I` (individual, default), `E` (organization).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TemplateType")]
        public string TemplateType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "RegistrantContact.", this.RegistrantContact);
            this.SetParamObj(map, prefix + "AdminContact.", this.AdminContact);
            this.SetParamObj(map, prefix + "TechnicalContact.", this.TechnicalContact);
            this.SetParamObj(map, prefix + "BillingContact.", this.BillingContact);
            this.SetParamSimple(map, prefix + "TemplateType", this.TemplateType);
        }
    }
}

