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

namespace TencentCloud.Ssm.V20190923.Models
{
    using System.Collections.Generic;

    public class ListSecretsRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Start position of the query list, starting from 0. The default value is 0 if not set.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public ulong? Offset{ get; set; }

        /// <summary>
        /// <p>Maximum number of results returned for a single query. The default value is 20 if it is set to 0 or not set.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public ulong? Limit{ get; set; }

        /// <summary>
        /// <p>Sorting method by creation time. The default value is 0, which indicates descending order. 1 indicates ascending order.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OrderType")]
        public ulong? OrderType{ get; set; }

        /// <summary>
        /// <p>Filters by credential status.<br>The default value is 0, which indicates querying all.<br>1 -- Indicates querying the list of Enabled credentials.<br>2 -- Indicates querying the list of Disabled credentials.<br>3 -- Indicates querying the list of PendingDelete credentials.<br>4 -- Indicates PendingCreate.<br>5 -- Indicates CreateFailed.<br>The PendingCreate and CreateFailed statuses only take effect when SecretType is a cloud product credential.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("State")]
        public ulong? State{ get; set; }

        /// <summary>
        /// <p>Filters by credential name. An empty value indicates no filtering.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SearchSecretName")]
        public string SearchSecretName{ get; set; }

        /// <summary>
        /// <p>Tag filter condition.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagFilters")]
        public TagFilter[] TagFilters{ get; set; }

        /// <summary>
        /// <p>0 -- Indicates a user-defined credential. The default value is 0.<br>1 -- Indicates a user cloud product credential.<br>2 -- Indicates an SSH key pair credential.<br>3 -- Indicates a cloud API key pair credential.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecretType")]
        public ulong? SecretType{ get; set; }

        /// <summary>
        /// <p>This parameter only takes effect when the SecretType parameter value is 1.<br>When the SecretType value is 1:<br>If the ProductName value is empty, it indicates querying all types of cloud product credentials.<br>If the ProductName value is a specified cloud product value such as Mysql, it indicates querying Mysql database credentials.<br>If the ProductName value contains multiple cloud product values, such as Mysql,Tdsql-mysql,Tdsql_C_Mysql (multiple values separated by commas), it indicates querying credentials of three cloud product types.<br>For the supported cloud product list, call the DescribeSupportedProducts API.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProductName")]
        public string ProductName{ get; set; }

        /// <summary>
        /// <p>Credential encryption type</p><p>Valid values:</p><ul><li>0: KMS key encryption</li><li>1: Soft key encryption</li></ul><p>Default value: 0</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EncryptType")]
        public ulong? EncryptType{ get; set; }

        /// <summary>
        /// <p>Cloud product instance ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceID")]
        public string InstanceID{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamSimple(map, prefix + "OrderType", this.OrderType);
            this.SetParamSimple(map, prefix + "State", this.State);
            this.SetParamSimple(map, prefix + "SearchSecretName", this.SearchSecretName);
            this.SetParamArrayObj(map, prefix + "TagFilters.", this.TagFilters);
            this.SetParamSimple(map, prefix + "SecretType", this.SecretType);
            this.SetParamSimple(map, prefix + "ProductName", this.ProductName);
            this.SetParamSimple(map, prefix + "EncryptType", this.EncryptType);
            this.SetParamSimple(map, prefix + "InstanceID", this.InstanceID);
        }
    }
}

