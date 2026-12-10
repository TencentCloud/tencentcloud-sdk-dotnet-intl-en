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

namespace TencentCloud.Cls.V20201016.Models
{
    using System.Collections.Generic;

    public class CreateConsoleRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Access method: public - public network, internal - private network</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccessMode")]
        public string[] AccessMode{ get; set; }

        /// <summary>
        /// <p>Login method</p><p>Enumeration value:</p><ul><li>0: Account password authentication</li><li>1: Anonymous login</li><li>2: Third-party authentication login</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LoginMode")]
        public ulong? LoginMode{ get; set; }

        /// <summary>
        /// <p>Custom domain name prefix</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DomainPrefix")]
        public string DomainPrefix{ get; set; }

        /// <summary>
        /// <p>User account information</p><p>"Account password authentication" is required for login method</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Accounts")]
        public ConsoleAccount[] Accounts{ get; set; }

        /// <summary>
        /// <p>Anonymous login account information</p><p>"Anonymous login" is a required login method.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AnonymousLogin")]
        public AnonymousLoginInfo AnonymousLogin{ get; set; }

        /// <summary>
        /// <p>Private network type, defaults to 0</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IntranetType")]
        public ulong? IntranetType{ get; set; }

        /// <summary>
        /// <p>Private network region</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IntranetRegion")]
        public string IntranetRegion{ get; set; }

        /// <summary>
        /// <p>Private network VpcId</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcId")]
        public string VpcId{ get; set; }

        /// <summary>
        /// <p>Private subnet SubnetId</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubnetId")]
        public string SubnetId{ get; set; }

        /// <summary>
        /// <p>Auth role information</p><p>"Third-party authentication login" is a required login method.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuthRoles")]
        public AuthRoleInfo[] AuthRoles{ get; set; }

        /// <summary>
        /// <p>Tag description list. By specifying this parameter, you can simultaneously bind tags to the corresponding log topic. Supports up to 10 tag key-value pairs. The same resource can only be bound to the same tag key.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public Tag[] Tags{ get; set; }

        /// <summary>
        /// <p>Custom hidden parameter</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HideParams")]
        public string[] HideParams{ get; set; }

        /// <summary>
        /// <p>Access Control Rule</p><p>The "third-party authentication login" login method requires the AccessMode: internal && Action: ACCEPT rule.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccessControlRules")]
        public AccessControlRule[] AccessControlRules{ get; set; }

        /// <summary>
        /// <p>Remark</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Remarks")]
        public string Remarks{ get; set; }

        /// <summary>
        /// <p>Customize menu</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Menus")]
        public string[] Menus{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "AccessMode.", this.AccessMode);
            this.SetParamSimple(map, prefix + "LoginMode", this.LoginMode);
            this.SetParamSimple(map, prefix + "DomainPrefix", this.DomainPrefix);
            this.SetParamArrayObj(map, prefix + "Accounts.", this.Accounts);
            this.SetParamObj(map, prefix + "AnonymousLogin.", this.AnonymousLogin);
            this.SetParamSimple(map, prefix + "IntranetType", this.IntranetType);
            this.SetParamSimple(map, prefix + "IntranetRegion", this.IntranetRegion);
            this.SetParamSimple(map, prefix + "VpcId", this.VpcId);
            this.SetParamSimple(map, prefix + "SubnetId", this.SubnetId);
            this.SetParamArrayObj(map, prefix + "AuthRoles.", this.AuthRoles);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
            this.SetParamArraySimple(map, prefix + "HideParams.", this.HideParams);
            this.SetParamArrayObj(map, prefix + "AccessControlRules.", this.AccessControlRules);
            this.SetParamSimple(map, prefix + "Remarks", this.Remarks);
            this.SetParamArraySimple(map, prefix + "Menus.", this.Menus);
        }
    }
}

